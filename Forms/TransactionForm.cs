using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using KisiselButceTakip.Models;
using KisiselButceTakip.Services;
using Transaction = KisiselButceTakip.Models.Transaction;

namespace KisiselButceTakip.Forms;

/// <summary>
/// Gelir ve gider işlemlerini DevExpress GridControl ile listeleyen, ay bazında filtreleyen ve yöneten ana işlem formudur.
/// </summary>
public class TransactionForm : XtraForm
{
    private readonly TransactionService _transactionService = new();
    private readonly CategoryService _categoryService = new();
    private readonly AccountService _accountService = new();

    private ComboBoxEdit _cmbMonth = null!;
    private SpinEdit _spYear = null!;
    private SimpleButton _btnAdd = null!;
    private SimpleButton _btnEdit = null!;
    private SimpleButton _btnDelete = null!;
    private GridControl _gridControl = null!;
    private GridView _gridView = null!;
    private LabelControl _lblSummary = null!;

    private bool _isInitializing = true;

    public TransactionForm()
    {
        InitializeLayout();
        _isInitializing = false;
        LoadTransactions();
    }

    private void InitializeLayout()
    {
        Text = "Kişisel Bütçe Takip - İşlemler";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(860, 520);
        ClientSize = new Size(980, 620);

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
            Width = 130
        };
        _cmbMonth.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbMonth.Properties.Items.AddRange(new object[]
        {
            "Tüm Aylar",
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
        _cmbMonth.SelectedIndex = DateTime.Today.Month;
        _cmbMonth.SelectedIndexChanged += FilterChanged;

        LabelControl lblYear = new()
        {
            Text = "Yıl:",
            Location = new Point(185, 18),
            AutoSizeMode = LabelAutoSizeMode.Default
        };

        _spYear = new SpinEdit
        {
            Location = new Point(214, 14),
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
            Location = new Point(320, 13),
            Width = 90,
            Height = 30
        };
        ApplyButtonStyle(_btnAdd, Color.FromArgb(46, 139, 87));
        _btnAdd.Click += BtnAdd_Click;

        _btnEdit = new SimpleButton
        {
            Text = "Düzenle",
            Location = new Point(418, 13),
            Width = 90,
            Height = 30
        };
        ApplyButtonStyle(_btnEdit, Color.FromArgb(30, 111, 217));
        _btnEdit.Click += BtnEdit_Click;

        _btnDelete = new SimpleButton
        {
            Text = "Sil",
            Location = new Point(516, 13),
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

        PanelControl bottomPanel = new()
        {
            Dock = DockStyle.Bottom,
            Height = 38,
            Padding = new Padding(12, 8, 12, 8)
        };

        _lblSummary = new LabelControl
        {
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None,
            Text = "Kayıtlar yükleniyor..."
        };
        _lblSummary.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        bottomPanel.Controls.Add(_lblSummary);

        Controls.Add(_gridControl);
        Controls.Add(topPanel);
        Controls.Add(bottomPanel);
    }

    private void ConfigureGridView()
    {
        _gridView.OptionsBehavior.Editable = false;
        _gridView.OptionsView.ShowGroupPanel = false;
        _gridView.OptionsView.EnableAppearanceEvenRow = true;
        _gridView.OptionsSelection.EnableAppearanceFocusedCell = false;

        _gridView.Columns.Clear();

        GridColumn colDate = _gridView.Columns.AddVisible(nameof(Transaction.Date), "Tarih");
        colDate.DisplayFormat.FormatType = FormatType.DateTime;
        colDate.DisplayFormat.FormatString = "dd.MM.yyyy";
        colDate.Width = 100;

        GridColumn colCategory = _gridView.Columns.AddVisible("Category.Name", "Kategori");
        colCategory.Width = 140;

        GridColumn colAccount = _gridView.Columns.AddVisible("Account.Name", "Hesap");
        colAccount.Width = 160;

        GridColumn colDescription = _gridView.Columns.AddVisible(nameof(Transaction.Description), "Açıklama");
        colDescription.Width = 280;

        GridColumn colAmount = _gridView.Columns.AddVisible(nameof(Transaction.Amount), "Tutar (TL)");
        colAmount.DisplayFormat.FormatType = FormatType.Numeric;
        colAmount.DisplayFormat.FormatString = "N2";
        colAmount.Width = 120;

        _gridView.RowCellStyle += GridView_RowCellStyle;
        _gridView.DoubleClick += (_, _) => EditSelectedTransaction();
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

    private void GridView_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.RowHandle < 0 || e.Column.FieldName != nameof(Transaction.Amount))
        {
            return;
        }

        if (_gridView.GetRow(e.RowHandle) is not Transaction transaction || transaction.Category is null)
        {
            return;
        }

        if (transaction.Category.Type == CategoryType.Gelir)
        {
            e.Appearance.ForeColor = Color.FromArgb(46, 139, 87);
        }
        else if (transaction.Category.Type == CategoryType.Gider)
        {
            e.Appearance.ForeColor = Color.FromArgb(214, 69, 69);
        }

        e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
        e.Appearance.Options.UseForeColor = true;
        e.Appearance.Options.UseFont = true;
    }

    private void FilterChanged(object? sender, EventArgs e)
    {
        if (_isInitializing)
        {
            return;
        }

        _spYear.Enabled = _cmbMonth.SelectedIndex > 0;
        LoadTransactions();
    }

    private void LoadTransactions()
    {
        int selectedMonth = _cmbMonth.SelectedIndex;
        int selectedYear = Convert.ToInt32(_spYear.Value);

        ServiceResult<List<Transaction>> result = selectedMonth == 0
            ? _transactionService.GetAll()
            : _transactionService.GetByMonth(selectedYear, selectedMonth);

        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        List<Transaction> transactions = result.Data ?? [];
        _gridControl.DataSource = transactions;
        _gridView.BestFitColumns();

        UpdateSummary(transactions);
    }

    private void UpdateSummary(List<Transaction> transactions)
    {
        // SQLite decimal kısıtı nedeniyle özet toplamlar bellekte hesaplanır.
        decimal totalIncome = transactions
            .Where(t => t.Category?.Type == CategoryType.Gelir)
            .Sum(t => t.Amount);

        decimal totalExpense = transactions
            .Where(t => t.Category?.Type == CategoryType.Gider)
            .Sum(t => t.Amount);

        decimal net = totalIncome - totalExpense;

        _lblSummary.Text = $"Kayıt: {transactions.Count}   |   Toplam Gelir: {totalIncome:N2} TL   |   Toplam Gider: {totalExpense:N2} TL   |   Net: {net:N2} TL";
    }

    private Transaction? GetSelectedTransaction()
    {
        return _gridView.GetFocusedRow() as Transaction;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using TransactionEditForm editForm = new(_transactionService, _categoryService, _accountService);
        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadTransactions();
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        EditSelectedTransaction();
    }

    private void EditSelectedTransaction()
    {
        Transaction? selected = GetSelectedTransaction();
        if (selected is null)
        {
            MessageBox.Show("Lütfen düzenlemek için bir işlem seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using TransactionEditForm editForm = new(_transactionService, _categoryService, _accountService, selected);
        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadTransactions();
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        Transaction? selected = GetSelectedTransaction();
        if (selected is null)
        {
            MessageBox.Show("Lütfen silmek için bir işlem seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"\"{selected.Date:dd.MM.yyyy} - {selected.Amount:N2} TL\" tutarındaki işlemi silmek istediğinize emin misiniz?",
            "Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        ServiceResult result = _transactionService.Delete(selected.Id);
        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        LoadTransactions();
    }
}
