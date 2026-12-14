using System;
using System.Windows.Forms;

namespace TutorApp.Form
{
    /// <summary>
    /// Модальное окно для ввода причины отклонения заявки
    /// </summary>
    public partial class RejectReasonForm : System.Windows.Forms.Form
    {
        /// <summary>
        /// Введённая пользователем причина отказа
        /// </summary>
        public string Reason { get; private set; } = string.Empty;

        /// <summary>
        /// Конструктор формы
        /// </summary>
        public RejectReasonForm()
        {
            InitializeComponent();
            this.Text = "Укажите причину отказа";
        }

        /// <summary>
        /// Обработчик кнопки подтверждения
        /// </summary>
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReason.Text))
            {
                MessageBox.Show("Пожалуйста, введите причину отказа.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Reason = txtReason.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        /// <summary>
        /// Обработчик кнопки отмены
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}