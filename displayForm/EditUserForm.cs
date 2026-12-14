using System;
using System.Windows.Forms;

namespace TutorApp.Form
{
    /// <summary>
    /// Модальное окно редактирования данных пользователя
    /// Форма не работает с сущностями БД, а возвращает введённые данные через свойства
    /// </summary>
    public partial class EditUserForm : System.Windows.Forms.Form
    {
        /// <summary>
        /// Новое ФИО, введённое пользователем
        /// </summary>
        public string FullName { get; private set; } = string.Empty;

        /// <summary>
        /// Новый телефон, введённый пользователем
        /// </summary>
        public string Phone { get; private set; } = string.Empty;

        /// <summary>
        /// Конструктор формы редактирования
        /// </summary>
        /// <param name="currentFullName">Текущее ФИО для отображения</param>
        /// <param name="currentPhone">Текущий телефон для отображения</param>
        public EditUserForm(string currentFullName, string currentPhone)
        {
            InitializeComponent();
            txtFullName.Text = currentFullName;
            txtPhone.Text = currentPhone;
        }

        /// <summary>
        /// Обработчик кнопки сохранения
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите телефон.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            FullName = txtFullName.Text.Trim();
            Phone = txtPhone.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// Обработчик кнопки отмены
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}