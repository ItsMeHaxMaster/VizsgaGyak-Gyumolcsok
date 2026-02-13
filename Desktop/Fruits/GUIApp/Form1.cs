using System.ComponentModel;
using DataAccess;
using GUIApp.Services;

namespace GUIApp
{
    public partial class Form1 : Form
    {
        private readonly FruitApiService _apiService;
        private BindingList<Gyumolcs> fruits = new BindingList<Gyumolcs>();
        private Dictionary<int, Erkezes> arrivals = new Dictionary<int, Erkezes>();

        public Form1()
        {
            InitializeComponent();
            _apiService = new FruitApiService("http://localhost:3000");
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            listBoxFruits.DataSource = fruits;
            listBoxFruits.DisplayMember = "Nev";
            
            btnNew.Click += buttonAdd_Click;
            btnEdit.Click += buttonEdit_Click;
            btnDelete.Click += buttonDelete_Click;
            listBoxFruits.SelectedIndexChanged += ListBoxFruits_SelectedIndexChanged;
            
            await dataUpdate();
        }

        private void ListBoxFruits_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxFruits.SelectedItem is Gyumolcs selectedFruit)
            {
                LoadFruitDetailsToGridAsync(selectedFruit);
            }
        }

        private async void LoadFruitDetailsToGridAsync(Gyumolcs fruit)
        {
            var arrivals = await _apiService.GetArrivalsAsync(fruit.gyumolcsid);
            fruit.Erkezesek.Clear();
            foreach (var arrival in arrivals)
            {
                fruit.Erkezesek.Add(arrival);
            }
            dataGridViewArrivals.DataSource = null;
            dataGridViewArrivals.DataSource = fruit.Erkezesek;
        }

        private async Task dataUpdate()
        {
            fruits.Clear();
            var loadedFruits = await _apiService.GetAllFruitsAsync();
            foreach (var fruit in loadedFruits)
            {
                fruits.Add(fruit);
            }
            arrivals.Clear();
        }

        private async void buttonAdd_Click(object sender, EventArgs e)
        {
            var newFruit = new Gyumolcs(0, "New fruit", "Description", "New fruit", "Alt text", "image.jpg");
            bool success = await _apiService.AddFruitAsync(newFruit);
            if (success)
            {
                MessageBox.Show("Fruit added successfully!");
                await dataUpdate();
            }
        }

        private async void buttonEdit_Click(object sender, EventArgs e)
        {
            if (listBoxFruits.SelectedItem is Gyumolcs selectedFruit)
            {
                selectedFruit.Nev = "Edited fruit";
                bool success = await _apiService.UpdateFruitAsync(selectedFruit.gyumolcsid, selectedFruit);
                if (success)
                {
                    MessageBox.Show("Fruit updated successfully!");
                    await dataUpdate();
                }
            }
            else
            {
                MessageBox.Show("Please select a fruit to edit!");
            }
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            if (listBoxFruits.SelectedItem is Gyumolcs selectedFruit)
            {
                var result = MessageBox.Show($"Are you sure you want to delete: {selectedFruit.Nev}?", "Confirm", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    bool success = await _apiService.DeleteFruitAsync(selectedFruit.gyumolcsid);
                    if (success)
                    {
                        MessageBox.Show("Fruit deleted successfully!");
                        await dataUpdate();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a fruit to delete!");
            }
        }
    }
}
