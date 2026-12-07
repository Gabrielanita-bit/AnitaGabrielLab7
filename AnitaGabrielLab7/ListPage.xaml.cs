using System.Globalization;
using SQLite;
using AnitaGabrielLab7.Data;
using AnitaGabrielLab7.Models;

namespace AnitaGabrielLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    // Primeste parametrii transmisi prin GoToAsync
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value) && value is ShopList slist)
            BindingContext = slist;
        else
            BindingContext = new ShopList();
    }

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync("Date incomplete",
                "Introduceti descrierea listei de cumparaturi.", "OK");
            return;
        }

        // Sarcina 2: bugetul trebuie sa fie un numar pozitiv
        string budgetText = (budgetEntry.Text ?? string.Empty).Trim().Replace(',', '.');
        if (!decimal.TryParse(budgetText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal budget)
            || budget <= 0)
        {
            await DisplayAlertAsync("Buget invalid",
                "Bugetul trebuie sa fie un numar pozitiv.", "OK");
            return;
        }
        slist.Budget = budget;

        slist.Date = DateTime.Now;
        try
        {
            await database.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (SQLiteException)
        {
            // descrierea trebuie sa fie unica (atributul [Unique])
            await DisplayAlertAsync("Eroare",
                "Exista deja o lista cu aceasta descriere.", "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        // o lista noua, nesalvata (ID = 0), nu exista inca in baza de date
        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync("Confirmare",
                $"Stergeti lista \u201e{slist.Description}\u201d?", "Da", "Nu");
            if (!confirm)
                return;

            await database.DeleteShopListAsync(slist);
        }
        await Shell.Current.GoToAsync("..");
    }
}
