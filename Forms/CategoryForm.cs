using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using KisiselButceTakip.Models;
using KisiselButceTakip.Services;

namespace KisiselButceTakip.Forms;

/// <summary>
/// Gelir ve gider kategorilerini DevExpress GridControl üzerinde listeleyen ve yöneten formdur.
/// </summary>
public class CategoryForm : XtraForm
{
    private readonly CategoryService _categoryService = new();

    private SimpleButton _btnAdd = null!;
    private SimpleButton _btnEdit = null!;
    private SimpleButton _btnDelete = null!;
    private GridControl _gridControl = null!;
    private GridView _gridView = null!;

    public CategoryForm()
    {
        InitializeLayout();
        LoadCategories();
    }

    private void InitializeLayout()
    {
        Text = "Kişisel Bütçe Takip - Kategoriler";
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

        Controls.Add(_gridControl);
        Controls.Add(topPanel);
    }

    private void ConfigureGridView()
    {
        _gridView.OptionsBehavior.Editable = false;
        _gridView.OptionsView.ShowGroupPanel = false;
        _gridView.OptionsView.EnableAppearanceEvenRow = true;
        _gridView.OptionsSelection.EnableAppearanceFocusedCell = false;

        _gridView.Columns.Clear();

        GridColumn colName = _gridView.Columns.AddVisible(nameof(Category.Name), "Kategori Adı");
        colName.Width = 280;

        GridColumn colType = _gridView.Columns.AddVisible(nameof(Category.Type), "Tür");
        colType.Width = 140;

        _gridView.DoubleClick += (_, _) => EditSelectedCategory();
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

    private void LoadCategories()
    {
        ServiceResult<List<Category>> result = _categoryService.GetAll();
        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _gridControl.DataSource = result.Data ?? [];
        _gridView.BestFitColumns();
    }

    private Category? GetSelectedCategory()
    {
        return _gridView.GetFocusedRow() as Category;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using CategoryEditForm editForm = new(_categoryService);
        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadCategories();
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        EditSelectedCategory();
    }

    private void EditSelectedCategory()
    {
        Category? selected = GetSelectedCategory();
        if (selected is null)
        {
            MessageBox.Show("Lütfen düzenlemek için bir kategori seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using CategoryEditForm editForm = new(_categoryService, selected);
        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadCategories();
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        Category? selected = GetSelectedCategory();
        if (selected is null)
        {
            MessageBox.Show("Lütfen silmek için bir kategori seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"\"{selected.Name}\" kategorisini silmek istediğinize emin misiniz?",
            "Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        ServiceResult result = _categoryService.Delete(selected.Id);
        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        LoadCategories();
    }
}
