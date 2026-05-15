using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Linq;

namespace Form_Validation_Test
{
    public partial class Form1 : Form
    {
        // 1. Шаблони для перевірки (Регулярні вирази)
        // Кириличний шаблон:
        // Дозволяє велику літеру, після якої йдуть малі, дефіси або апострофи.
        // Частина ([-'’\s][А-ЩЬЮЯҐЄІЇ][а-щьюяґєії'’-]*) дозволяє повторювані блоки, 
        // які починаються з роздільника і великої літери.
        private string ukrPattern = @"^[А-ЩЬЮЯҐЄІЇ][а-щьюяґєії'’-]*([-'’\s][А-ЩЬЮЯҐЄІЇ][а-щьюяґєії'’-]*)*$";

        // Латинський шаблон:
        private string engPattern = @"^[A-Z][a-z]*([-'’\s][A-Z][a-z]*)*$";

        // Створюємо меню для автозаповнення Email
        //ContextMenuStrip emailMenu;

        public Form1()
        {
            InitializeComponent();
            SetupEmailLogic();
            UpdateButtonSaveState();

        }


        // 2. Універсальний метод для перевірки (валідації)
        private void CheckField(TextBox box, Label statusLabel, string fieldName, bool isEnglish = false)
        {
            string pattern = isEnglish ? engPattern : ukrPattern;
            string langName = isEnglish ? "англійською" : "українською";

            if (string.IsNullOrWhiteSpace(box.Text))
            {
                box.BackColor = Color.MistyRose;
                statusLabel.Text = "\u26A0 Поле не може бути порожнім";
                statusLabel.ForeColor = Color.OrangeRed;
                statusLabel.Visible = true;
                return;
            }

            if (char.IsLower(box.Text[0]))
            {
                box.BackColor = Color.MistyRose;
                statusLabel.Text = $"\u2715 {fieldName} має бути з великої букви";
                statusLabel.ForeColor = Color.Red;
                statusLabel.Visible = true;
            }
            else if (Regex.IsMatch(box.Text, pattern))
            {
                box.BackColor = Color.LightGreen;
                statusLabel.Text = "\u2713 Все введено правильно";
                statusLabel.ForeColor = Color.Green;
                statusLabel.Visible = true;
            }
            else
            {
                box.BackColor = Color.MistyRose;
                statusLabel.Text = $"\u2715 Помилка: введіть {fieldName} {langName}";
                statusLabel.ForeColor = Color.Red;
                statusLabel.Visible = true;
            }


            // ДОДАЄМО В САМИЙ КІНЕЦЬ МЕТОДУ:
            UpdateButtonSaveState();
        }

        // --- 3. ПОДІЇ ДЛЯ УКРАЇНСЬКИХ ПОЛІВ (Кирилиця) ---
        private void txtSurnameUA_Leave(object sender, EventArgs e) => CheckField(txtSurnameUA, statusSurnameUA, "прізвище");
        private void txtNameUA_Leave(object sender, EventArgs e) => CheckField(txtNameUA, statusNameUA, "ім'я");
        private void txtMiddleNameUA_Leave(object sender, EventArgs e) => CheckField(txtMiddleNameUA, statusMiddleNameUA, "по-батькові");

        // --- 4. ПОДІЇ ДЛЯ АНГЛІЙСЬКИХ ПОЛІВ (Латиниця) ---
        private void txtSurnameENG_Leave(object sender, EventArgs e) => CheckField(txtSurnameEN, label9, "прізвище", true);
        private void txtNameENG_Leave(object sender, EventArgs e) => CheckField(txtNameEN, label8, "ім'я", true);
        private void txtMiddleNameENG_Leave(object sender, EventArgs e)
        {
            CheckField(txtMiddleNameEN, label10, "по-батькові", true);
            label10.BringToFront();
        }



        // ======================================================================
        // ======================================================================
        // ======================================================================


        // --- 5. ПЕРЕВІРКА ТЕЛЕФОНУ ---
        // Словник операторів України (винесіть на рівень класу)
        // 1. Словник операторів (на рівні класу)
        private readonly Dictionary<string, string> ukraineOperators = new Dictionary<string, string>
            {
                { "67", "Kyivstar" }, { "68", "Kyivstar" }, { "96", "Kyivstar" }, { "97", "Kyivstar" }, { "98", "Kyivstar" },
                { "50", "Vodafone" }, { "66", "Vodafone" }, { "95", "Vodafone" }, { "99", "Vodafone" },
                { "63", "lifecell" }, { "73", "lifecell" }, { "93", "lifecell" },
                { "91", "3Mob" }, { "92", "PEOPLEnet" }, { "94", "Intertelecom" }
            };

        // 2. Основна логіка перевірки
        private void txtPhone_Leave(object sender, EventArgs e)
        {
            // Якщо користувач нічого не ввів (маска містить лише +380 і X)
            // MaskedTextBox.Text повертає рядок з маскою, наприклад "+380 XX XXX XX XX"
            // Перевіряємо чи заповнені цифри крім стандартного +380
            string digitsOnly = new string(txtPhone.Text.Where(char.IsDigit).ToArray());

            // Якщо введено тільки "380" (довжина 3), значить поле порожнє
            if (digitsOnly.Length <= 3)
            {
                UpdateUI(Color.MistyRose, "⚠ Поле не може бути порожнім", Color.Red);
                return;
            }

            // Якщо маска не заповнена до кінця
            if (!txtPhone.MaskCompleted)
            {
                UpdateUI(Color.MistyRose, "⚠ Номер введено не повністю", Color.Red);
                return;
            }

            // Витягуємо код оператора (це 4-та та 5-та цифри в рядку "38098...")
            // Індекси 3 та 4 у рядку digitsOnly
            string operatorCode = digitsOnly.Substring(3, 2);

            if (ukraineOperators.TryGetValue(operatorCode, out string operatorName))
            {
                // Успіх - використовуємо Color.Green згідно вашого запиту
                UpdateUI(Color.LightGreen, $"✓ правильно, оператор {operatorName}", Color.Green);
            }
            else
            {
                UpdateUI(Color.MistyRose, "✕ Невідомий оператор України", Color.Red);
            }


            // БЕЗ ЦЬОГО РЯДКА КНОПКА НЕ ДІЗНАЄТЬСЯ ПРО ЗМІНИ:
            UpdateButtonSaveState();

        }

        // 3. Оновлений метод статусу (додано зміну кольору тексту мітки)
        private void UpdateUI(Color backColor, string message, Color textColor)
        {
            txtPhone.BackColor = backColor;
            label101.Text = message;
            label101.ForeColor = textColor; // Колір самого тексту (червоний або зелений)
            label101.Visible = true;
        }










        // ======================================================================
        // ======================================================================
        // ======================================================================

        // --- 6. ПЕРЕВІРКА ТА АВТОЗАПОВНЕННЯ EMAIL ---

        // Подія зміни тексту для виклику меню при натисканні @
        // --- БЛОК ЛОГІКИ ДЛЯ EMAIL (МОЖНА ВСТАВИТИ ВНИЗУ) ---

        // --- ОНОВЛЕНИЙ БЛОК ЛОГІКИ З ПОВНИМ EMAIL (ВСТАВИТИ ВНИЗУ) ---

        // --- ФІНАЛЬНИЙ БЛОК ЛОГІКИ: БЕЗ ВТРАТИ ФОКУСУ ТА З РОЗУМНИМ ПОШУКОМ ---

        private ContextMenuStrip emailMenu;
        private string[] allDomains = { 
            // Міжнародні гіганти (найпопулярніші в Україні)
            "gmail.com", "outlook.com", "icloud.com", "yahoo.com", "hotmail.com", "live.com",
    
            // Українські сервіси
            "ukr.net", "i.ua", "email.ua", "meta.ua", "online.ua", "uapóst.com",
    
            // Провайдери та спец. домени
            "voliacable.com", "kyivstar.ua", "v.ua"
        };
        private void SetupEmailLogic()
        {
            emailMenu = new ContextMenuStrip
            {
                ShowCheckMargin = false,
                ShowImageMargin = false,
                AutoClose = false,
                Font = new Font("Segoe UI", 12F),
                BackColor = Color.White,
                AutoSize = false, // Залишаємо вимкненим
                Width = textBox11.Width // Фіксуємо ширину
            };

            textBox11.TextChanged += textBox11_TextChanged;
            textBox11.Leave += textBox11_Leave;
        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {
            if (emailMenu == null) return;

            string text = textBox11.Text;
            int atIndex = text.LastIndexOf('@');

            if (atIndex != -1 && text.Length > atIndex + 1)
            {
                string login = text.Substring(0, atIndex);
                string domainPart = text.Substring(atIndex + 1);

                var filtered = allDomains
                    .Where(d => d.StartsWith(domainPart, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (filtered.Any())
                {
                    emailMenu.Items.Clear();
                    foreach (var domain in filtered)
                    {
                        string fullEmailSuggestion = $"{login}@{domain}";
                        var item = new ToolStripMenuItem(fullEmailSuggestion);

                        // Налаштовуємо вигляд кожного пункту
                        item.AutoSize = false;
                        item.Width = emailMenu.Width;
                        item.Height = 30; // Чітко задаємо висоту рядка

                        item.Click += (s, ev) =>
                        {
                            textBox11.Text = fullEmailSuggestion;
                            textBox11.SelectionStart = textBox11.Text.Length;
                            textBox11.Focus();
                            emailMenu.Close();
                        };
                        emailMenu.Items.Add(item);
                    }

                    // РОЗРАХУНОК ВИСОТИ: 
                    // Кількість пунктів * висоту одного пункту + невеликий відступ для рамки
                    int totalHeight = (emailMenu.Items.Count * 30) + 4;
                    emailMenu.Height = totalHeight;

                    if (!emailMenu.Visible)
                    {
                        emailMenu.Show(textBox11, new Point(0, textBox11.Height));
                    }

                    textBox11.Focus();
                }
                else { emailMenu.Close(); }
            }
            else { emailMenu.Close(); }
        }

        private void textBox11_Leave(object sender, EventArgs e)
        {
            // Закриваємо меню, якщо користувач просто клікнув в інше місце
            emailMenu.Close();

            // Валідація
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (string.IsNullOrWhiteSpace(textBox11.Text))
            {
                textBox11.BackColor = Color.MistyRose;
                label13.Text = "⚠ Поле не може бути порожнім";
                label13.ForeColor = Color.OrangeRed;
                label13.Visible = true;
            }
            else if (Regex.IsMatch(textBox11.Text, pattern))
            {
                textBox11.BackColor = Color.LightGreen;
                label13.Text = "✓ E-mail введено правильно";
                label13.ForeColor = Color.Green;
                label13.Visible = true;
            }
            else
            {
                textBox11.BackColor = Color.MistyRose;
                label13.Text = "✕ Некоректний формат E-mail";
                label13.ForeColor = Color.Red;
                label13.Visible = true;
            }
        }


        // ======================================================================

        // --- ЛОГІКА ДЛЯ КНОПОК: ОЧИЩЕННЯ ТА КОПІЮВАННЯ ---

        // 1. МЕТОД ОЧИЩЕННЯ (для кнопки "Очистити")
        private void btnClear_Click(object sender, EventArgs e)
        {
            // Очищаємо всі елементи керування на формі
            foreach (Control c in this.Controls)
            {
                // Очищаємо TextBox
                if (c is TextBox tb)
                {
                    tb.Clear();
                    tb.BackColor = Color.White;
                }
                // Очищаємо MaskedTextBox (наш телефон)
                else if (c is MaskedTextBox mtb)
                {
                    mtb.Clear();
                    mtb.BackColor = Color.White;
                }

                // Якщо елементи всередині контейнерів (GroupBox/Panel)
                if (c.HasChildren)
                {
                    foreach (Control subC in c.Controls)
                    {
                        if (subC is TextBox subTb) { subTb.Clear(); subTb.BackColor = Color.White; }
                        if (subC is MaskedTextBox subMtb) { subMtb.Clear(); subMtb.BackColor = Color.White; }
                    }
                }
            }

            // Ховаємо статуси (переконайтеся, що імена співпадають)
            var statusLabels = new[] { statusSurnameUA, statusNameUA, statusMiddleNameUA, label8, label9, label10, label13, label101 };
            foreach (var lbl in statusLabels) { if (lbl != null) lbl.Visible = false; }

            UpdateButtonSaveState();
        }

        // 2. ЛОГІКА КНОПКИ "ЗБЕРЕГТИ В БУФЕР"
        private void UpdateButtonSaveState()
        {
            bool allFieldsValid = true;

            // Важливо: перерахуйте тут всі контроли точно за їхніми іменами (Name)
            Control[] controlsToVerify = {
        txtSurnameUA, txtNameUA, txtMiddleNameUA,
        txtSurnameEN, txtNameEN, txtMiddleNameEN,
        textBox11, txtPhone
    };

            foreach (var c in controlsToVerify)
            {
                // Якщо хоча б одне поле не зелене — кнопка вимкнена
                if (c.BackColor != Color.LightGreen)
                {
                    allFieldsValid = false;
                    break;
                }
            }

            if (allFieldsValid)
            {
                btnSaveToBuffer.Enabled = true;
                btnSaveToBuffer.Text = "Зберегти в буфер";
                btnSaveToBuffer.BackColor = Color.LightGreen; // Робимо її помітною
            }
            else
            {
                btnSaveToBuffer.Enabled = false;
                btnSaveToBuffer.Text = "Збереження недоступне";
                btnSaveToBuffer.BackColor = SystemColors.Control; // Стандартний колір
            }
        }

        // Сама подія натискання кнопки збереження
        private void btnSaveToBuffer_Click(object sender, EventArgs e)
        {
            // Використовуємо String.Join та масив рядків для ідеальної чистоти
            string[] lines = {
        $"ПІБ: {txtSurnameUA.Text.Trim()} {txtNameUA.Text.Trim()} {txtMiddleNameUA.Text.Trim()}",
        $"ПІБ (EN): {txtSurnameEN.Text.Trim()} {txtNameEN.Text.Trim()} {txtMiddleNameEN.Text.Trim()}",
        $"E-mail: {textBox11.Text.Trim()}",
        $"Телефон: {txtPhone.Text.Trim()}"
    };

            string finalData = string.Join(Environment.NewLine, lines);

            Clipboard.SetText(finalData);
            MessageBox.Show("Дані успішно скопійовані без зайвих пробілів!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            btnClear_Click(sender, e);
        }

        private void btnSaveToBuffer_Click_1(object sender, EventArgs e)
        {
            btnSaveToBuffer_Click(sender, e);
        }





        // ======================================================================
        // ======================================================================



    }
}