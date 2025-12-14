using System;
using SiposRaulMihaiLab7.Models;

namespace SiposRaulMihaiLab7;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var shopl = (ShopList)BindingContext;
        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }

    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            new ProductPage((ShopList)BindingContext)
            {
                BindingContext = new Product()
            });
    }

    async void OnDeleteItemClicked(object sender, EventArgs e)
    {
        if (listView.SelectedItem is Product p)
        {
            var shopList = (ShopList)BindingContext;

            var lp = new ListProduct
            {
                ShopListID = shopList.ID,
                ProductID = p.ID
            };

            await App.Database.DeleteListProductAsync(lp);

            listView.ItemsSource = await App.Database.GetListProductsAsync(shopList.ID);
        }
    }
}
