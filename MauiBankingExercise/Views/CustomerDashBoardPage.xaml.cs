using MauiBankingExercise.Models;
using MauiBankingExercise.ViewModels;
using MauiBankingExercise.Services;

namespace MauiBankingExercise.Views
{
    public partial class CustomerDashBoardPage : ContentPage
    {
        private BankingDatabaseService _service;
        public CustomerDashBoardPage(int customerId)
        { 
            InitializeComponent();
            BindingContext = new CustomerDashBoardViewModel(customerId);

        }

        private async void OnAccountSelected(object sender, SelectionChangedEventArgs e)
        {
            Console.WriteLine("Account clicked");
            if (e.CurrentSelection.FirstOrDefault() is Account selectedAccount)
            {
                Console.WriteLine($"Navigating to account {selectedAccount.AccountId}");
                await Navigation.PushAsync(new CreateTransactionPage(selectedAccount.AccountId));
            }
            ((CollectionView)sender).SelectedItem = null;
        }
    }
}