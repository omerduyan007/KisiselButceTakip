using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KisiselButceTakip.Models;
using KisiselButceTakip.Services;

namespace KisiselButceTakip.Forms;

/// <summary>
/// Yeni kategori eklemek veya mevcut bir kategoriyi düzenlemek için kullanılan modal penceredir.
/// </summary>
public class CategoryEditForm : XtraForm
{
    private readonly CategoryService _categoryService;
    private readonly Category? _editingCategory;

    private TextEdit _txtName = null!;
    private ComboBoxEdit _cmbType = null!;
    private SimpleButton _btnSave = null!;
    private SimpleButton _btnCancel = null!;

    public CategoryEditForm(CategoryService categoryService, Category? categoryToEdit = null)
    {
        _categoryService = categoryService ?? throw new ArgumentNullException(nameof(categoryService));
        _editingCategory = categoryToEdit;

        InitializeLayout();
        BindInitialValues();
    }

    private void InitializeLayout()
    {
        Text = _editingCategory is null ? "Yeni Kategori Ekle" : "Kategori Düzenle";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(380, 185);

        TableLayoutPanel table = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            Padding = new Padding(16)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _txtName = new TextEdit
        {
            Dock = DockStyle.Fill
        };
        _txtName.Properties.MaxLength = 100;

        _cmbType = new ComboBoxEdit
        {
            Dock = DockStyle.Fill
        };
        _cmbType.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbType.Properties.Items.Add(CategoryType.Gelir);
        _cmbType.Properties.Items.Add(CategoryType.Gider);

        AddFormRow(table, 0, "Kategori Adı:", _txtName);
        AddFormRow(table, 1, "Tür:", _cmbType);

        FlowLayoutPanel buttonPanel = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 10, 0, 0)
        };

        _btnCancel = new SimpleButton
        {
            Text = "İptal",
            Width = 90,
            Height = 32,
            DialogResult = DialogResult.Cancel
        };
        _btnCancel.Appearance.BackColor = Color.FromArgb(108, 117, 125);
        _btnCancel.Appearance.ForeColor = Color.White;
        _btnCancel.Appearance.Options.UseBackColor = true;
        _btnCancel.Appearance.Options.UseForeColor = true;

        _btnSave = new SimpleButton
        {
            Text = "Kaydet",
            Width = 90,
            Height = 32
        };
        _btnSave.Appearance.BackColor = Color.FromArgb(46, 139, 87);
        _btnSave.Appearance.ForeColor = Color.White;
        _btnSave.Appearance.Options.UseBackColor = true;
        _btnSave.Appearance.Options.UseForeColor = true;
        _btnSave.Click += BtnSave_Click;

        buttonPanel.Controls.Add(_btnCancel);
        buttonPanel.Controls.Add(_btnSave);

        table.Controls.Add(buttonPanel, 0, 2);
        table.SetColumnSpan(buttonPanel, 2);

        Controls.Add(table);
        AcceptButton = _btnSave;
        CancelButton = _btnCancel;
    }

    private static void AddFormRow(TableLayoutPanel table, int rowIndex, string labelText, Control editor)
    {
        LabelControl label = new()
        {
            Text = labelText,
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        label.Appearance.TextOptions.VAlignment = VertAlignment.Center;

        table.Controls.Add(label, 0, rowIndex);
        table.Controls.Add(editor, 1, rowIndex);
    }

    private void BindInitialValues()
    {
        if (_editingCategory is not null)
        {
            _txtName.Text = _editingCategory.Name;
            _cmbType.SelectedItem = _editingCategory.Type;
        }
        else
        {
            _cmbType.SelectedItem = CategoryType.Gider;
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtName.Text))
        {
            MessageBox.Show("Kategori adı boş olamaz.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtName.Focus();
            return;
        }

        if (_cmbType.SelectedItem is not CategoryType selectedType)
        {
            MessageBox.Show("Lütfen bir kategori türü seçin.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _cmbType.Focus();
            return;
        }

        try
        {
            Category category = new(_txtName.Text, selectedType);
            ServiceResult result;

            if (_editingCategory is null)
            {
                result = _categoryService.Add(category);
            }
            else
            {
                category.Id = _editingCategory.Id;
                result = _categoryService.Update(category);
            }

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ErrorMessages.Clean(ex), "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
