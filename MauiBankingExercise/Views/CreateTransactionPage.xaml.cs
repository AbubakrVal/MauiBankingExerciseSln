using Microsoft.Maui.Controls;
using MauiBankingExercise.ViewModels;
using MauiBankingExercise.Services;
using MauiBankingExercise.Models;


namespace MauiBankingExercise.Views
{
    public partial class CreateTransactionPage : ContentPage
    {
        private BankingDatabaseService? _service;
        public CreateTransactionPage(int AccountId)
        {
            InitializeComponent();
            BindingContext = new TransactionViewModel(AccountId);
        }
    }
}