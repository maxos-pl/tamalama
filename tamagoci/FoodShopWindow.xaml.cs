using System;
using System.Windows;

namespace tamagoci
{
    public partial class FoodShopWindow : Window
    {
        private int currentMoney;
        private Action<int, string> onPurchase;

        public FoodShopWindow(int money, Action<int, string> purchaseCallback)
        {
            InitializeComponent();
            currentMoney = money;
            onPurchase = purchaseCallback;
            MoneyLabel.Text = $"Ваши деньги: ${currentMoney}";
        }

        private void BuySimpleFood_Click(object sender, RoutedEventArgs e)
        {
            int cost = 10;
            if (currentMoney >= cost)
            {
                onPurchase(cost, "Обычная еда");
                this.Close();
            }
            else
            {
                MessageBox.Show("Недостаточно денег!");
            }
        }

        private void BuyTastyFood_Click(object sender, RoutedEventArgs e)
        {
            int cost = 25;
            if (currentMoney >= cost)
            {
                onPurchase(cost, "Вкусная еда");
                this.Close();
            }
            else
            {
                MessageBox.Show("Недостаточно денег!");
            }
        }

        private void CloseShop_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
} 