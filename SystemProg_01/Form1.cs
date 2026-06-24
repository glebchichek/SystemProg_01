using Timer = System.Windows.Forms.Timer;
using SystemProg_01.Models;
namespace SystemProg_01
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, double> fuelPrices = new Dictionary<string, double>
        {
            { "А-76", 6.40 },
            { "А-92", 7.20 },
            { "А-95", 8.10 },
            { "Дизель", 7.50 }
        };
        private readonly Dictionary<string, double> cafeItems = new Dictionary<string, double>
        {
            { "Хот-дог", 4.00 },
            { "Гамбургер", 5.40 },
            { "Картошка-фри", 4.80 },
            { "Кока-кола", 3.20 },
            { "Сендвич", 6.00 },
            { "Кофе", 2.50 }
        };
        private ComboBox cbFuelType;
        private Label lblPrice;
        private RadioButton rbLiters;
        private RadioButton rbAmount;
        private NumericUpDown nudLiters;
        private NumericUpDown nudAmount;
        private Label lblFuelTotal;

        private List<CheckBox> chkCafeItems = new List<CheckBox>();
        private List<NumericUpDown> nudCafeQuantities = new List<NumericUpDown>();
        private Label lblCafeTotal;

        private Label lblTotal;
        private Button btnCalculate;
        private Button btnClear;
        private Label lblRevenue;
        private Timer clearTimer;
        private int timerCounter = 0;

        private double totalRevenue = 0;

        public Form1()
        {
            clearTimer = new Timer();
            InitializeComponent();
            InitializeCustomControls();
            InitializeDefaultValues();
            SetupEvents();
            SetupTimer();
        }

        private void InitializeCustomControls()
        {
            Text = "BestOil - Автозаправка";
            Size = new Size(700, 600);
            BackColor = Color.FromArgb(240, 248, 255);

            GroupBox gbFuel = new GroupBox
            {
                Text = "⛽ Автозаправка",
                Location = new Point(20, 20),
                Size = new Size(320, 200),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            Label lblFuelType = new Label
            {
                Text = "Бензин:",
                Location = new Point(20, 30),
                Size = new Size(80, 25),
                Font = new Font("Segoe UI", 10)
            };
            cbFuelType = new ComboBox
            {
                Location = new Point(100, 30),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10),
                DataSource = new BindingSource(fuelPrices.Keys.ToList(), null)
            };
            Label lblPriceLabel = new Label
            {
                Text = "Цена:",
                Location = new Point(20, 70),
                Size = new Size(80, 25),
                Font = new Font("Segoe UI", 10)
            };
            lblPrice = new Label
            {
                Text = "0,00 грн.",
                Location = new Point(100, 70),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };
            rbLiters = new RadioButton
            {
                Text = "Количество",
                Location = new Point(20, 110),
                Size = new Size(100, 25),
                Checked = true,
                Font = new Font("Segoe UI", 10)
            };
            rbAmount = new RadioButton
            {
                Text = "Сумма",
                Location = new Point(130, 110),
                Size = new Size(90, 25),
                Font = new Font("Segoe UI", 10)
            };
            nudLiters = new NumericUpDown
            {
                Location = new Point(20, 145),
                Size = new Size(100, 25),
                Minimum = 0,
                Maximum = 1000,
                DecimalPlaces = 1,
                Font = new Font("Segoe UI", 10)
            };
            nudAmount = new NumericUpDown
            {
                Location = new Point(130, 145),
                Size = new Size(100, 25),
                Minimum = 0,
                Maximum = 10000,
                DecimalPlaces = 2,
                Font = new Font("Segoe UI", 10),
                Enabled = false
            };
            gbFuel.Controls.AddRange(new Control[] {
                lblFuelType, cbFuelType,
                lblPriceLabel, lblPrice,
                rbLiters, rbAmount,
                nudLiters, nudAmount
            });
            GroupBox gbCafe = new GroupBox
            {
                Text = "☕ Мини-кафе",
                Location = new Point(360, 20),
                Size = new Size(310, 200),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            int yPos = 30;
            foreach (var item in cafeItems)
            {
                CheckBox chk = new CheckBox
                {
                    Text = item.Key,
                    Location = new Point(10, yPos),
                    Size = new Size(100, 25),
                    Font = new Font("Segoe UI", 10),
                    Tag = item.Key
                };
                chk.CheckedChanged += CafeItemCheckedChanged;

                NumericUpDown nudQty = new NumericUpDown
                {
                    Location = new Point(120, yPos),
                    Size = new Size(50, 25),
                    Minimum = 1,
                    Maximum = 99,
                    Value = 1,
                    Font = new Font("Segoe UI", 10),
                    Enabled = false,
                    Tag = item.Key
                };
                Label lblItemPrice = new Label
                {
                    Text = $"{item.Value:F2} грн.",
                    Location = new Point(180, yPos),
                    Size = new Size(80, 25),
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Color.DarkBlue
                };
                gbCafe.Controls.Add(chk);
                gbCafe.Controls.Add(nudQty);
                gbCafe.Controls.Add(lblItemPrice);

                chkCafeItems.Add(chk);
                nudCafeQuantities.Add(nudQty);

                yPos += 30;
            }
            GroupBox gbTotal = new GroupBox
            {
                Text = "💳 К оплате",
                Location = new Point(20, 240),
                Size = new Size(650, 150),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            btnCalculate = new Button
            {
                Text = "Рассчитать",
                Location = new Point(20, 30),
                Size = new Size(120, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCalculate.Click += BtnCalculate_Click;

            btnClear = new Button
            {
                Text = "Очистить",
                Location = new Point(160, 30),
                Size = new Size(120, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.OrangeRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };
            btnClear.Click += BtnClear_Click;

            Label lblFuelTotalLabel = new Label
            {
                Text = "Топливо:",
                Location = new Point(330, 30),
                Size = new Size(80, 25),
                Font = new Font("Segoe UI", 10)
            };
            lblFuelTotal = new Label
            {
                Text = "0,00 грн.",
                Location = new Point(410, 30),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };
            Label lblCafeTotalLabel = new Label
            {
                Text = "Кафе:",
                Location = new Point(330, 60),
                Size = new Size(80, 25),
                Font = new Font("Segoe UI", 10)
            };
            lblCafeTotal = new Label
            {
                Text = "0,00 грн.",
                Location = new Point(410, 60),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            Label lblTotalLabel = new Label
            {
                Text = "ИТОГО:",
                Location = new Point(330, 100),
                Size = new Size(120, 35),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.DarkRed
            };
            lblTotal = new Label
            {
                Text = "0,00 грн.",
                Location = new Point(450, 100),
                Size = new Size(150, 35),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DarkRed,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Label lblRevenueLabel = new Label
            {
                Text = "Выручка за день:",
                Location = new Point(20, 100),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10)
            };
            lblRevenue = new Label
            {
                Text = "0,00 грн.",
                Location = new Point(150, 100),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.Purple
            };
            gbTotal.Controls.AddRange(new Control[] {
                btnCalculate, btnClear,
                lblFuelTotalLabel, lblFuelTotal,
                lblCafeTotalLabel, lblCafeTotal,
                lblTotalLabel, lblTotal,
                lblRevenueLabel, lblRevenue
            });
            Controls.Add(gbFuel);
            Controls.Add(gbCafe);
            Controls.Add(gbTotal);
        }

        private void InitializeDefaultValues()
        {
            if (cbFuelType.Items.Count > 0)
                cbFuelType.SelectedIndex = 0;
            ResetAllFields();
        }

        private void SetupEvents()
        {
            cbFuelType.SelectedIndexChanged += FuelTypeChanged;
            rbLiters.CheckedChanged += FuelOptionChanged;
            rbAmount.CheckedChanged += FuelOptionChanged;
            nudLiters.ValueChanged += FuelValueChanged;
            nudAmount.ValueChanged += FuelValueChanged;
        }

        private void SetupTimer()
        {
            clearTimer = new Timer();
            clearTimer.Interval = 10000;
            clearTimer.Tick += ClearTimer_Tick;
        }

        private void FuelTypeChanged(object sender, EventArgs e)
        {
            if (cbFuelType.SelectedItem != null)
            {
                string fuelType = cbFuelType.SelectedItem.ToString();
                if (fuelPrices.ContainsKey(fuelType))
                {
                    lblPrice.Text = $"{fuelPrices[fuelType]:F2} грн.";
                }
            }
            UpdateFuelTotal();
        }

        private void FuelOptionChanged(object sender, EventArgs e)
        {
            if (rbLiters.Checked)
            {
                nudLiters.Enabled = true;
                nudAmount.Enabled = false;
                nudAmount.Value = 0;
            }
            else if (rbAmount.Checked)
            {
                nudLiters.Enabled = false;
                nudAmount.Enabled = true;
                nudLiters.Value = 0;
            }
            UpdateFuelTotal();
        }

        private void FuelValueChanged(object sender, EventArgs e)
        {
            UpdateFuelTotal();
        }

        private void CafeItemCheckedChanged(object sender, EventArgs e)
        {
            CheckBox chk = sender as CheckBox;
            if (chk != null)
            {
                int index = chkCafeItems.IndexOf(chk);
                if (index >= 0 && index < nudCafeQuantities.Count)
                {
                    nudCafeQuantities[index].Enabled = chk.Checked;
                    if (!chk.Checked)
                        nudCafeQuantities[index].Value = 1;
                }
                UpdateCafeTotal();
            }
        }
        private void UpdateFuelTotal()
        {
            if (cbFuelType.SelectedItem == null) return;

            string fuelType = cbFuelType.SelectedItem.ToString();
            double price = fuelPrices[fuelType];
            double total = 0;

            if (rbLiters.Checked && nudLiters.Value > 0)
            {
                total = (double)nudLiters.Value * price;
            }
            else if (rbAmount.Checked && nudAmount.Value > 0)
            {
                total = (double)nudAmount.Value;
            }

            lblFuelTotal.Text = $"{total:F2} грн.";
            UpdateTotal();
        }

        private void UpdateCafeTotal()
        {
            double total = 0;
            for (int i = 0; i < chkCafeItems.Count; i++)
            {
                if (chkCafeItems[i].Checked)
                {
                    string itemName = chkCafeItems[i].Tag.ToString();
                    if (cafeItems.ContainsKey(itemName))
                    {
                        total += cafeItems[itemName] * (double)nudCafeQuantities[i].Value;
                    }
                }
            }
            lblCafeTotal.Text = $"{total:F2} грн.";
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            double fuelTotal = 0;
            double cafeTotal = 0;

            try
            {
                string fuelText = lblFuelTotal.Text.Replace(" грн.", "").Replace(",", ".");
                fuelTotal = double.Parse(fuelText, System.Globalization.CultureInfo.InvariantCulture);
            }
            catch { fuelTotal = 0; }

            try
            {
                string cafeText = lblCafeTotal.Text.Replace(" грн.", "").Replace(",", ".");
                cafeTotal = double.Parse(cafeText, System.Globalization.CultureInfo.InvariantCulture);
            }
            catch { cafeTotal = 0; }

            double total = fuelTotal + cafeTotal;
            lblTotal.Text = $"{total:F2} грн.";
        }

        private void ResetAllFields()
        {
            if (cbFuelType.Items.Count > 0)
                cbFuelType.SelectedIndex = 0;
            nudLiters.Value = 0;
            nudAmount.Value = 0;
            rbLiters.Checked = true;

            foreach (var chk in chkCafeItems)
            {
                chk.Checked = false;
            }
            foreach (var nud in nudCafeQuantities)
            {
                nud.Value = 1;
                nud.Enabled = false;
            }

            lblFuelTotal.Text = "0,00 грн.";
            lblCafeTotal.Text = "0,00 грн.";
            lblTotal.Text = "0,00 грн.";
            btnClear.Enabled = false;
            clearTimer.Stop();
            timerCounter = 0;
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            UpdateFuelTotal();
            UpdateCafeTotal();
            UpdateTotal();

            try
            {
                double total = double.Parse(lblTotal.Text.Replace(" грн.", ""), System.Globalization.CultureInfo.InvariantCulture);
                if (total > 0)
                {
                    totalRevenue += total;
                    lblRevenue.Text = $"{totalRevenue:F2} грн.";
                }
            }
            catch { }

            btnClear.Enabled = true;
            timerCounter = 0;
            clearTimer.Start();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ResetAllFields();
            btnClear.Enabled = false;
            clearTimer.Stop();
        }

        private void ClearTimer_Tick(object sender, EventArgs e)
        {
            timerCounter++;
            if (timerCounter >= 10)
            {
                clearTimer.Stop();
                DialogResult result = MessageBox.Show(
                    "Очистить форму для следующего клиента?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    ResetAllFields();
                    btnClear.Enabled = false;
                }
                else
                {
                    timerCounter = 0;
                    clearTimer.Start();
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (totalRevenue > 0)
            {
                MessageBox.Show(
                    $"Общая выручка за день: {totalRevenue:F2} грн.",
                    "Закрытие смены",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
    }
}
