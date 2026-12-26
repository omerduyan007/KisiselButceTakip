using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using KisiselButceTakip.Services;

namespace KisiselButceTakip.Forms;

/// <summary>
/// Seçili ay ve yıl için kategori bazlı bütçe durumunu renkli satırlarla listeleyen ve yöneten formdur.
/// </summary>
public class BudgetForm : XtraForm
{
    private readonly BudgetService _budgetService = new();
    private readonly CategoryService _categoryService = new();

    private ComboBoxEdit _cmbMonth = null!;
    private SpinEdit _spYear = null!;
    private SimpleButton _btnAdd = null!;
    private SimpleButton _btnEdit = null!;
    private SimpleButton _btnDelete = null!;
    private GridControl _gridControl = null!;
    private GridView _gridView = null!;

    private bool _isInitializing = true;

    public BudgetForm()
    {
        InitializeLayout();
        _isInitializing = false;
        LoadBudgets();
    }

    private void InitializeLayout()
    {
        Text = "Kişisel Bütçe Takip - Bütçeler";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(820, 480);
        ClientSize = new Size(920, 560);

        PanelControl topPanel = new()
        {
            Dock = DockStyle.Top,
            Height = 56,
            Padding = new Padding(12, 10, 12, 10)
        };

        LabelControl lblMonth = new()
        {
            Text = "Ay:",
            Location = new Point(12, 18),
            AutoSizeMode = LabelAutoSizeMode.Default
        };

        _cmbMonth = new ComboBoxEdit
        {
            Location = new Point(40, 14),
            Width = 125
        };
        _cmbMonth.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbMonth.Properties.Items.AddRange(new object[]
        {
            "Ocak",
            "Şubat",
            "Mart",
            "Nisan",
            "Mayıs",
            "Haziran",
            "Temmuz",
            "Ağustos",
            "Eylül",
            "Ekim",
            "Kasım",
            "Aralık"
        });
        _cmbMonth.SelectedIndex = DateTime.Today.Month - 1;
        _cmbMonth.SelectedIndexChanged += FilterChanged;

        LabelControl lblYear = new()
        {
            Text = "Yıl:",
            Location = new Point(180, 18),
            AutoSizeMode = LabelAutoSizeMode.Default
        };

        _spYear = new SpinEdit
        {
            Location = new Point(208, 14),
            Width = 85
        };
        _spYear.Properties.MinValue = 2000;
        _spYear.Properties.MaxValue = 2100;
        _spYear.Properties.IsFloatValue = false;
        _spYear.Value = DateTime.Today.Year;
        _spYear.EditValueChanged += FilterChanged;

        _btnAdd = new SimpleButton
        {
            Text = "Ekle",
            Location = new Point(315, 13),
            Width = 90,
            Height = 30
        };
        ApplyButtonStyle(_btnAdd, Color.FromArgb(46, 139, 87));
        _btnAdd.Click += BtnAdd_Click;

        _btnEdit = new SimpleButton
        {
            Text = "Düzenle",
            Location = new Point(413, 13),
            Width = 90,
            Height = 30
        };
        ApplyButtonStyle(_btnEdit, Color.FromArgb(30, 111, 217));
        _btnEdit.Click += BtnEdit_Click;

        _btnDelete = new SimpleButton
        {
            Text = "Sil",
            Location = new Point(511, 13),
            Width = 90,
            Height = 30
        };
        ApplyButtonStyle(_btnDelete, Color.FromArgb(214, 69, 69));
        _btnDelete.Click += BtnDelete_Click;

        topPanel.Controls.AddRange(new Control[]
        {
            lblMonth,
            _cmbMonth,
            lblYear,
            _spYear,
            _btnAdd,
            _btnEdit,
            _btnDelete
        });

        _gridControl = new GridControl
        {
            Dock = DockStyle.Fill
        };
        _gridView = new GridView(_gridControl);
        _gridControl.MainView = _gridView;
        _gridControl.ViewCollection.AddRange(new BaseView[] { _gridView });

        ConfigureGridView();

        Controls.Add(_gridControl);
        Controls.Add(topPanel);
    }

    private void ConfigureGridView()
    {
        _gridView.OptionsBehavior.Editable = false;
        _gridView.OptionsView.ShowGroupPanel = false;
        _gridView.OptionsSelection.EnableAppearanceFocusedCell = false;

        _gridView.Columns.Clear();

        GridColumn colCategory = _gridView.Columns.AddVisible(nameof(BudgetSummary.CategoryName), "Kategori");
        colCategory.Width = 180;

        GridColumn colLimit = _gridView.Columns.AddVisible(nameof(BudgetSummary.MonthlyLimit), "Limit (TL)");
        colLimit.DisplayFormat.FormatType = FormatType.Numeric;
        colLimit.DisplayFormat.FormatString = "N2";
        colLimit.Width = 130;

        GridColumn colSpent = _gridView.Columns.AddVisible(nameof(BudgetSummary.SpentAmount), "Harcanan (TL)");
        colSpent.DisplayFormat.FormatType = FormatType.Numeric;
        colSpent.DisplayFormat.FormatString = "N2";
        colSpent.Width = 130;

        GridColumn colRemaining = _gridView.Columns.AddVisible(nameof(BudgetSummary.RemainingAmount), "Kalan (TL)");
        colRemaining.DisplayFormat.FormatType = FormatType.Numeric;
        colRemaining.DisplayFormat.FormatString = "N2";
        colRemaining.Width = 130;

        GridColumn colUsage = _gridView.Columns.AddVisible(nameof(BudgetSummary.UsagePercentage), "Kullanım %");
        colUsage.DisplayFormat.FormatType = FormatType.Numeric;
        colUsage.DisplayFormat.FormatString = "0.00'%'";
        colUsage.Width = 110;

        GridColumn colStatus = _gridView.Columns.AddVisible(nameof(BudgetSummary.Status), "Durum");
        colStatus.Width = 110;

        _gridView.RowStyle += GridView_RowStyle;
        _gridView.DoubleClick += (_, _) => EditSelectedBudget();
    }

    private static void ApplyButtonStyle(SimpleButton button, Color backColor)
    {
        button.Appearance.BackColor = backColor;
        button.Appearance.ForeColor = Color.White;
        button.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        button.Appearance.Options.UseBackColor = true;
        button.Appearance.Options.UseForeColor = true;
        button.Appearance.Options.UseFont = true;
    }

    private void GridView_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (e.RowHandle < 0)
        {
            return;
        }

        if (_gridView.GetRow(e.RowHandle) is not BudgetSummary summary)
        {
            return;
        }

        switch (summary.Status)
        {
            case BudgetStatus.Normal:
                e.Appearance.BackColor = Color.FromArgb(223, 245, 225);
                e.Appearance.ForeColor = Color.FromArgb(27, 94, 32);
                break;

            case BudgetStatus.Uyarı:
                e.Appearance.BackColor = Color.FromArgb(255, 248, 205);
                e.Appearance.ForeColor = Color.FromArgb(133, 100, 4);
                break;

            case BudgetStatus.Aşıldı:
                e.Appearance.BackColor = Color.FromArgb(253, 224, 224);
                e.Appearance.ForeColor = Color.FromArgb(155, 28, 28);
                break;
        }

        e.HighPriority = true;
    }

    private void FilterChanged(object? sender, EventArgs e)
    {
        if (_isInitializing)
        {
            return;
        }

        LoadBudgets();
    }

    private int GetSelectedMonth() => _cmbMonth.SelectedIndex + 1;

    private int GetSelectedYear() => Convert.ToInt32(_spYear.Value);

    private void LoadBudgets()
    {
        ServiceResult<List<BudgetSummary>> result = _budgetService.GetMonthlyBudgetStatus(GetSelectedYear(), GetSelectedMonth());
        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _gridControl.DataSource = result.Data ?? [];
        _gridView.BestFitColumns();
    }

    private BudgetSummary? GetSelectedBudget()
    {
        return _gridView.GetFocusedRow() as BudgetSummary;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using BudgetEditForm editForm = new(_budgetService, _categoryService, GetSelectedYear(), GetSelectedMonth());
        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadBudgets();
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        EditSelectedBudget();
    }

    private void EditSelectedBudget()
    {
        BudgetSummary? selected = GetSelectedBudget();
        if (selected is null)
        {
            MessageBox.Show("Lütfen düzenlemek için bir bütçe kaydı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using BudgetEditForm editForm = new(_budgetService, _categoryService, selected.Year, selected.Month, selected);
        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadBudgets();
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        BudgetSummary? selected = GetSelectedBudget();
        if (selected is null)
        {
            MessageBox.Show("Lütfen silmek için bir bütçe kaydı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"\"{selected.CategoryName}\" ({selected.Month:D2}/{selected.Year}) bütçe limitini silmek istediğinize emin misiniz?",
            "Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        ServiceResult result = _budgetService.Delete(selected.BudgetId);
        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        LoadBudgets();
    }
}
