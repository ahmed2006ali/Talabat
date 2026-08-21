using System;
using System.Windows.Forms;

namespace Talabat
{
    public partial class RestaurantIdInputForm : Form
    {
        public RestaurantIdInputForm()
        {
            InitializeComponent();
        }

        public string RestaurantId => txtRestaurantId.Text.Trim();
    }
}
