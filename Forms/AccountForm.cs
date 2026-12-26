using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using KisiselButceTakip.Models;
using KisiselButceTakip.Services;

namespace KisiselButceTakip.Forms;

/// <summary>
/// Finansal hesapları DevExpress GridControl üzerinde listeleyen ve yöneten formdur.
/// </summary>
public class AccountForm : XtraForm
{
    private readonly AccountService _accountService = new();

    private SimpleButton _btnAdd = null!;
    private SimpleButton _btnEdit = null!;
    private SimpleButton _btnDelete = null!;
    private GridControl _gridControl = null!;
    private GridView _gridView = null!;
    private LabelControl _lblSummary = null!;

    public AccountForm()
    {
        InitializeLayout();
        LoadAccounts();
    }

    private void InitializeLayout()
    {
        Text = "Kişisel Bütçe Takip - Hesaplar";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(560, 420);
        ClientSize = new Size(640, 480);

        PanelControl topPanel = new()
        {
            Dock = DockStyle.Top,
            Height = 56,
            Padding = new Padding(12, 10, 12, 10)
        };

        _btnAdd = new SimpleButton
        {
            Text = "Ekle",
            Location = new Point(12, 13),
            Width = 90,
            Height = 30
        };
        ApplyButtonStyle(_btnAdd, Color.FromArgb(46, 139, 87));
        _btnAdd.Click += BtnAdd_Click;

        _btnEdit = new SimpleButton
        {
            Text = "Düzenle",
            Location = new Point(110, 13),
            Width = 90,
            Height = 30
        };
        ApplyButtonStyle(_btnEdit, Color.FromArgb(30, 111, 217));
        _btnEdit.Click += BtnEdit_Click;

        _btnDelete = new SimpleButton
        {
            Text = "Sil",
            Location = new Point(208, 13),
            Width = 90,
            Height = 30
        };
        ApplyButtonStyle(_btnDelete, Color.FromArgb(214, 69, 69));
        _btnDelete.Click += BtnDelete_Click;

        topPanel.Controls.AddRange(new Control[] { _btnAdd, _btnEdit, _btnDelete });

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
            Text = "Hesaplar yükleniyor..."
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

        GridColumn colName = _gridView.Columns.AddVisible(nameof(Account.Name), "Hesap Adı");
        colName.Width = 280;

        GridColumn colBalance = _gridView.Columns.AddVisible(nameof(Account.Balance), "Başlangıç Bakiyesi (TL)");
        colBalance.DisplayFormat.FormatType = FormatType.Numeric;
        colBalance.DisplayFormat.FormatString = "N2";
        colBalance.Width = 150;

        _gridView.DoubleClick += (_, _) => EditSelectedAccount();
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

    private void LoadAccounts()
    {
        ServiceResult<List<Account>> result = _accountService.GetAll();
        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        List<Account> accounts = result.Data ?? [];
        _gridControl.DataSource = accounts;
        _gridView.BestFitColumns();

        decimal totalBalance = accounts.Sum(a => a.Balance);
        _lblSummary.Text = $"Hesap Sayısı: {accounts.Count}   |   Toplam Başlangıç Bakiyesi: {totalBalance:N2} TL";
    }

    private Account? GetSelectedAccount()
    {
        return _gridView.GetFocusedRow() as Account;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using AccountEditForm editForm = new(_accountService);
        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadAccounts();
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        EditSelectedAccount();
    }

    private void EditSelectedAccount()
    {
        Account? selected = GetSelectedAccount();
        if (selected is null)
        {
            MessageBox.Show("Lütfen düzenlemek için bir hesap seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using AccountEditForm editForm = new(_accountService, selected);
        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadAccounts();
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        Account? selected = GetSelectedAccount();
        if (selected is null)
        {
            MessageBox.Show("Lütfen silmek için bir hesap seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"\"{selected.Name}\" hesabını silmek istediğinize emin misiniz?",
            "Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        ServiceResult result = _accountService.Delete(selected.Id);
        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        LoadAccounts();
    }
}
