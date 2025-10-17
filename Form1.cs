using System.Net;
using System.Net.Sockets;
using System.Text;

namespace marshrytizazya_hw_winforms_client
{
    public partial class Form1 : Form
    {
        // Клієнт UDP для отримання повідомлень
        private UdpClient? client;

        // Окремий потік для прослуховування повідомлень (щоб не зависав інтерфейс)
        private Thread? listenThread;

        // Прапорець що показує чи ми зараз слухаємо повідомлення
        private bool listening = false;

        // Порт на якому слухаємо (має співпадати з портом сервера)
        private readonly int port = 9050;

        // Тип повідомлень на який підписаний клієнт
        private string subscribedType = "Усі";

        public Form1()
        {
            InitializeComponent();

            // Заповнення ComboBox
            cmbSubscription.Items.AddRange(new[] { "Усі", "Новини", "Оголошення", "Технічне", "Загальне" });
            // За замовчуванням вибираємо "Усі" (індекс 0)
            cmbSubscription.SelectedIndex = 0;

            // Підключення обробників подій
            // Коли натиснуть кнопку "Підключитись" - викличеться метод btnConnect_Click
            btnConnect.Click += btnConnect_Click;
            // Коли натиснуть кнопку "Відключитись" - викличеться метод btnDisconnect_Click
            btnDisconnect.Click += btnDisconnect_Click;
            // Коли натиснуть кнопку "Очистити" - викличеться метод btnClear_Click
            btnClear.Click += btnClear_Click;

            // Кнопка "Відключитись" неактивна поки не підключимось
            btnDisconnect.Enabled = false;
        }

        private void btnConnect_Click(object? sender, EventArgs e)
        {
            // Якщо вже слухаємо - нічого не робимо (захист від повторного підключення)
            if (listening) return;

            try
            {
                // Беремо вибраний елемент з ComboBox (наприклад "Новини")
                subscribedType = cmbSubscription.SelectedItem?.ToString() ?? "Усі";
                // UdpClient слухає на вказаному порту (9050)
                client = new UdpClient(port);
                // Потік буде виконувати метод ListenMessages
                listenThread = new Thread(ListenMessages);
                // IsBackground = true означає що потік автоматично закриється при закритті програми
                listenThread.IsBackground = true;
                // Встановлюємо прапорець що ми слухаємо
                listening = true;
                // Запускаємо потік (він почне виконувати метод ListenMessages)
                listenThread.Start();

                // Змінюємо текст статусу
                lblStatus.Text = $"Стан: підключено (Підписка: {subscribedType})";
                // Вимикаємо кнопку "Підключитись" (вже підключені)
                btnConnect.Enabled = false;
                // Вмикаємо кнопку "Відключитись"
                btnDisconnect.Enabled = true;
                // Вимикаємо ComboBox щоб не можна було змінити підписку під час з'єднання
                cmbSubscription.Enabled = false;

                // Додаємо повідомлення в список
                lstMessages.Items.Add("Підключено до сервера");
            }
            catch (Exception ex)
            {
                // Якщо сталася помилка (наприклад порт зайнятий) - показуємо повідомлення
                MessageBox.Show($"Помилка підключення: {ex.Message}", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDisconnect_Click(object? sender, EventArgs e)
        {
            // Встановлюємо прапорець що треба зупинити прослуховування
            listening = false;
            // Закриваємо UDP клієнта (це зупинить прослуховування в іншому потоці)
            client?.Close();
            // Чекаємо максимум 1 секунду поки потік завершиться
            listenThread?.Join(1000);

            lblStatus.Text = "Стан: не підключено";
            btnConnect.Enabled = true;
            btnDisconnect.Enabled = false;
            cmbSubscription.Enabled = true;

            lstMessages.Items.Add("Відключено від сервера");
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            // Просто очищаємо список повідомлень
            lstMessages.Items.Clear();
        }

        private void ListenMessages()
        {
            // IPEndPoint - адреса з якої прийшло повідомлення
            // Any означає що приймаємо з будь-якої адреси
            IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);

            // Безкінечний цикл прослуховування
            while (listening)
            {
                try
                {
                    // Receive блокує потік поки не прийде повідомлення
                    byte[] data = client!.Receive(ref remoteEP);
                    // Декодуємо байти в текст (Unicode кодування)
                    string msg = Encoding.Unicode.GetString(data);

                    string[] parts = msg.Split('|');
                    // Якщо формат неправильний - пропускаємо
                    if (parts.Length < 3) continue;
                    // Витягуємо частини повідомлення
                    string type = parts[0];
                    bool isEmergency = bool.Parse(parts[1]);
                    string text = parts[2];

                    // Перевірка чи потрібно показувати повідомлення
                    if (isEmergency || subscribedType == "Усі" || subscribedType == type)
                    {
                        string prefix = isEmergency ? "[ЕКСТРЕНЕ] " : "";
                        string displayMsg = $"{prefix}[{type}] {text}";

                        // Invoke потрібен бо ми в окремому потоці, а змінювати UI можна тільки з головно
                        Invoke(() => lstMessages.Items.Add(displayMsg));
                    }
                }
                catch (SocketException)
                {
                    // SocketException буде коли закриємо сокет (це нормально при відключенні)
                    break; 
                }
                catch (Exception ex)
                {
                    // Інші помилки
                    if (listening)
                    {
                        // Показуємо помилку тільки якщо ще слухаємо
                        Invoke(() => lstMessages.Items.Add($"Помилка: {ex.Message}"));
                    }
                    break;
                }
            }
        }
        // Викликається коли закриваємо вікно програми
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Коректно закриваємо з'єднання
            listening = false;
            client?.Close();
            listenThread?.Join(1000);
            base.OnFormClosing(e);
        }
    }
}
