using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KisiselButceTakip.Models;
using KisiselButceTakip.Services;
using Transaction = KisiselButceTakip.Models.Transaction;

namespace KisiselButceTakip.Forms;

/// <summary>
/// Yeni işlem eklemek veya mevcut bir işlemi düzenlemek için kullanılan DevExpress iletişim penceresidir.
/// </summary>
public class TransactionEditForm : XtraForm
{
    private readonly TransactionService _transactionService;
    private readonly CategoryService _categoryService;
    private readonly AccountService _accountService;
    private readonly Transaction? _editingTransaction;

    private DateEdit _dtDate = null!;
    private SpinEdit _spAmount = null!;
    private LookUpEdit _lueCategory = null!;
    private LookUpEdit _lueAccount = null!;
    private TextEdit _txtDescription = null!;
    private SimpleButton _btnSave = null!;
    private SimpleButton _btnCancel = null!;

    public TransactionEditForm(
        TransactionService transactionService,
        CategoryService categoryService,
        AccountService accountService,
        Transaction? transactionToEdit = null)
    {
        _transactionService = transactionService ?? throw new ArgumentNullException(nameof(transactionService));
        _categoryService = categoryService ?? throw new ArgumentNullException(nameof(categoryService));
        _accountService = accountService ?? throw new ArgumentNullException(nameof(accountService));
        _editingTransaction = transactionToEdit;

        InitializeLayout();
        LoadLookUps();
        BindInitialValues();
    }

    private void InitializeLayout()
    {
        Text = _editingTransaction is null ? "Yeni İşlem Ekle" : "İşlem Düzenle";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(440, 290);

        TableLayoutPanel table = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 6,
            Padding = new Padding(16)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        for (int i = 0; i < 5; i++)
        {
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        }
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _dtDate = new DateEdit
        {
            Dock = DockStyle.Fill
        };
        _dtDate.Properties.DisplayFormat.FormatType = FormatType.DateTime;
        _dtDate.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
        _dtDate.Properties.EditFormat.FormatType = FormatType.DateTime;
        _dtDate.Properties.EditFormat.FormatString = "dd.MM.yyyy";

        _spAmount = new SpinEdit
        {
            Dock = DockStyle.Fill
        };
        _spAmount.Properties.MinValue = 0m;
        _spAmount.Properties.MaxValue = 100000000m;
        _spAmount.Properties.Increment = 10m;
        _spAmount.Properties.IsFloatValue = true;
        _spAmount.Properties.DisplayFormat.FormatType = FormatType.Numeric;
        _spAmount.Properties.DisplayFormat.FormatString = "N2";
        _spAmount.Properties.EditFormat.FormatType = FormatType.Numeric;
        _spAmount.Properties.EditFormat.FormatString = "N2";

        _lueCategory = new LookUpEdit
        {
            Dock = DockStyle.Fill
        };
        _lueCategory.Properties.NullText = "Kategori seçiniz...";
        _lueCategory.Properties.DisplayMember = nameof(Category.Name);
        _lueCategory.Properties.ValueMember = nameof(Category.Id);
        _lueCategory.Properties.Columns.Add(new LookUpColumnInfo(nameof(Category.Name), "Kategori"));
        _lueCategory.Properties.Columns.Add(new LookUpColumnInfo(nameof(Category.Type), "Tür"));

        _lueAccount = new LookUpEdit
        {
            Dock = DockStyle.Fill
        };
        _lueAccount.Properties.NullText = "Hesap seçiniz...";
        _lueAccount.Properties.DisplayMember = nameof(Account.Name);
        _lueAccount.Properties.ValueMember = nameof(Account.Id);
        _lueAccount.Properties.Columns.Add(new LookUpColumnInfo(nameof(Account.Name), "Hesap"));
        _lueAccount.Properties.Columns.Add(new LookUpColumnInfo(nameof(Account.Balance), "Başlangıç Bakiyesi (TL)", 130, FormatType.Numeric, "N2", true, HorzAlignment.Far));

        _txtDescription = new TextEdit
        {
            Dock = DockStyle.Fill
        };
        _txtDescription.Properties.MaxLength = 250;

        AddFormRow(table, 0, "Tarih:", _dtDate);
        AddFormRow(table, 1, "Tutar (TL):", _spAmount);
        AddFormRow(table, 2, "Kategori:", _lueCategory);
        AddFormRow(table, 3, "Hesap:", _lueAccount);
        AddFormRow(table, 4, "Açıklama:", _txtDescription);

        FlowLayoutPanel buttonPanel = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 10, 0, 0)
        };

        _btnCancel = new SimpleButton
        {
            Text = "İptal",
            Width = 95,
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
            Width = 95,
            Height = 32
        };
        _btnSave.Appearance.BackColor = Color.FromArgb(46, 139, 87);
        _btnSave.Appearance.ForeColor = Color.White;
        _btnSave.Appearance.Options.UseBackColor = true;
        _btnSave.Appearance.Options.UseForeColor = true;
        _btnSave.Click += BtnSave_Click;

        buttonPanel.Controls.Add(_btnCancel);
        buttonPanel.Controls.Add(_btnSave);

        table.Controls.Add(buttonPanel, 0, 5);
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

    private void LoadLookUps()
    {
        ServiceResult<List<Category>> categoryResult = _categoryService.GetAll();
        if (categoryResult.Success && categoryResult.Data is not null)
        {
            _lueCategory.Properties.DataSource = categoryResult.Data;
        }
        else
        {
            MessageBox.Show(categoryResult.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        ServiceResult<List<Account>> accountResult = _accountService.GetAll();
        if (accountResult.Success && accountResult.Data is not null)
        {
            _lueAccount.Properties.DataSource = accountResult.Data;
        }
        else
        {
            MessageBox.Show(accountResult.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BindInitialValues()
    {
        if (_editingTransaction is not null)
        {
            _dtDate.DateTime = _editingTransaction.Date;
            _spAmount.Value = _editingTransaction.Amount;
            _lueCategory.EditValue = _editingTransaction.CategoryId;
            _lueAccount.EditValue = _editingTransaction.AccountId;
            _txtDescription.Text = _editingTransaction.Description;
        }
        else
        {
            _dtDate.DateTime = DateTime.Today;
            _spAmount.Value = 0m;
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (_dtDate.EditValue is null)
        {
            MessageBox.Show("Lütfen geçerli bir tarih seçin.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _dtDate.Focus();
            return;
        }

        if (_dtDate.DateTime.Date > DateTime.Today)
        {
            MessageBox.Show("İşlem tarihi gelecekte olamaz.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _dtDate.Focus();
            return;
        }

        if (_spAmount.Value <= 0m)
        {
            MessageBox.Show("İşlem tutarı 0'dan büyük olmalıdır.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _spAmount.Focus();
            return;
        }

        if (_lueCategory.EditValue is not int categoryId || categoryId <= 0)
        {
            MessageBox.Show("Lütfen bir kategori seçin.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _lueCategory.Focus();
            return;
        }

        if (_lueAccount.EditValue is not int accountId || accountId <= 0)
        {
            MessageBox.Show("Lütfen bir hesap seçin.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _lueAccount.Focus();
            return;
        }

        try
        {
            Transaction transaction = new(
                _spAmount.Value,
                _dtDate.DateTime.Date,
                _txtDescription.Text,
                categoryId,
                accountId)
            {
                Category = null,
                Account = null
            };

            ServiceResult result;
            if (_editingTransaction is null)
            {
                result = _transactionService.Add(transaction);
            }
            else
            {
                transaction.Id = _editingTransaction.Id;
                result = _transactionService.Update(transaction);
            }

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
