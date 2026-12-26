using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KisiselButceTakip.Models;
using KisiselButceTakip.Services;

namespace KisiselButceTakip.Forms;

/// <summary>
/// Yeni aylık bütçe limiti eklemek veya mevcut limiti düzenlemek için kullanılan modal penceredir.
/// </summary>
public class BudgetEditForm : XtraForm
{
    private readonly BudgetService _budgetService;
    private readonly CategoryService _categoryService;
    private readonly int _defaultYear;
    private readonly int _defaultMonth;
    private readonly BudgetSummary? _editingBudget;

    private LookUpEdit _lueCategory = null!;
    private SpinEdit _spMonth = null!;
    private SpinEdit _spYear = null!;
    private SpinEdit _spMonthlyLimit = null!;
    private SimpleButton _btnSave = null!;
    private SimpleButton _btnCancel = null!;

    public BudgetEditForm(
        BudgetService budgetService,
        CategoryService categoryService,
        int defaultYear,
        int defaultMonth,
        BudgetSummary? budgetToEdit = null)
    {
        _budgetService = budgetService ?? throw new ArgumentNullException(nameof(budgetService));
        _categoryService = categoryService ?? throw new ArgumentNullException(nameof(categoryService));
        _defaultYear = defaultYear;
        _defaultMonth = defaultMonth;
        _editingBudget = budgetToEdit;

        InitializeLayout();
        LoadCategories();
        BindInitialValues();
    }

    private void InitializeLayout()
    {
        Text = _editingBudget is null ? "Yeni Bütçe Limiti Ekle" : "Bütçe Limiti Düzenle";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(400, 260);

        TableLayoutPanel table = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 5,
            Padding = new Padding(16)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        for (int i = 0; i < 4; i++)
        {
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        }
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _lueCategory = new LookUpEdit
        {
            Dock = DockStyle.Fill
        };
        _lueCategory.Properties.NullText = "Kategori seçiniz...";
        _lueCategory.Properties.DisplayMember = nameof(Category.Name);
        _lueCategory.Properties.ValueMember = nameof(Category.Id);
        _lueCategory.Properties.Columns.Add(new LookUpColumnInfo(nameof(Category.Name), "Kategori"));
        _lueCategory.Properties.Columns.Add(new LookUpColumnInfo(nameof(Category.Type), "Tür"));

        _spMonth = new SpinEdit
        {
            Dock = DockStyle.Fill
        };
        _spMonth.Properties.MinValue = 1;
        _spMonth.Properties.MaxValue = 12;
        _spMonth.Properties.IsFloatValue = false;

        _spYear = new SpinEdit
        {
            Dock = DockStyle.Fill
        };
        _spYear.Properties.MinValue = 2000;
        _spYear.Properties.MaxValue = 2100;
        _spYear.Properties.IsFloatValue = false;

        _spMonthlyLimit = new SpinEdit
        {
            Dock = DockStyle.Fill
        };
        _spMonthlyLimit.Properties.MinValue = 0m;
        _spMonthlyLimit.Properties.MaxValue = 100000000m;
        _spMonthlyLimit.Properties.Increment = 100m;
        _spMonthlyLimit.Properties.IsFloatValue = true;
        _spMonthlyLimit.Properties.DisplayFormat.FormatType = FormatType.Numeric;
        _spMonthlyLimit.Properties.DisplayFormat.FormatString = "N2";
        _spMonthlyLimit.Properties.EditFormat.FormatType = FormatType.Numeric;
        _spMonthlyLimit.Properties.EditFormat.FormatString = "N2";

        AddFormRow(table, 0, "Kategori:", _lueCategory);
        AddFormRow(table, 1, "Ay (1-12):", _spMonth);
        AddFormRow(table, 2, "Yıl:", _spYear);
        AddFormRow(table, 3, "Aylık Limit (TL):", _spMonthlyLimit);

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

        table.Controls.Add(buttonPanel, 0, 4);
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

    private void LoadCategories()
    {
        ServiceResult<List<Category>> result = _categoryService.GetAll();
        if (!result.Success || result.Data is null)
        {
            MessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        List<Category> expenseCategories = result.Data
            .Where(c => c.Type == CategoryType.Gider || (_editingBudget is not null && c.Id == _editingBudget.CategoryId))
            .ToList();

        _lueCategory.Properties.DataSource = expenseCategories;
    }

    private void BindInitialValues()
    {
        if (_editingBudget is not null)
        {
            _lueCategory.EditValue = _editingBudget.CategoryId;
            _spMonth.Value = _editingBudget.Month;
            _spYear.Value = _editingBudget.Year;
            _spMonthlyLimit.Value = _editingBudget.MonthlyLimit;
        }
        else
        {
            _spMonth.Value = _defaultMonth;
            _spYear.Value = _defaultYear;
            _spMonthlyLimit.Value = 0m;
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (_lueCategory.EditValue is not int categoryId || categoryId <= 0)
        {
            MessageBox.Show("Lütfen bir kategori seçin.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _lueCategory.Focus();
            return;
        }

        int month = Convert.ToInt32(_spMonth.Value);
        int year = Convert.ToInt32(_spYear.Value);

        if (_spMonthlyLimit.Value <= 0m)
        {
            MessageBox.Show("Aylık bütçe limiti 0'dan büyük olmalıdır.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _spMonthlyLimit.Focus();
            return;
        }

        try
        {
            Budget budget = new(categoryId, month, year, _spMonthlyLimit.Value)
            {
                Category = null
            };

            ServiceResult result;
            if (_editingBudget is null)
            {
                result = _budgetService.Add(budget);
            }
            else
            {
                budget.Id = _editingBudget.BudgetId;
                result = _budgetService.Update(budget);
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
