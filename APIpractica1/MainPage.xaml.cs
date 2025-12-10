using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using APIpractica1.Recursos;

namespace APIpractica1
{
    public partial class MainPage : ContentPage
    {
        private readonly HttpClient _httpClient = new();

       
        public ObservableCollection<ProductoTenis> Productos { get; } =
            new ObservableCollection<ProductoTenis>();

       
        private readonly List<ProductoTenis> _todosLosProductos = new();

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;

          
            _ = CargarTenisAsync();
        }

        private async Task CargarTenisAsync()
        {
            try
            {
          
                var url = "https://api.escuelajs.co/api/v1/categories/4/products";

                var json = await _httpClient.GetStringAsync(url);

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

              
                var lista = JsonSerializer.Deserialize<List<ProductoTenis>>(json, options);

                _todosLosProductos.Clear();
                Productos.Clear();

                if (lista != null && lista.Count > 0)
                {
                    var baseDate = DateTime.Today;

                    for (int i = 0; i < lista.Count; i++)
                    {
                        var p = lista[i];

                       
                        p.FechaAlta = baseDate.AddDays(-i);

                        _todosLosProductos.Add(p);
                        Productos.Add(p);
                    }

                    return; 
                }
            }
            catch (Exception)
            {

            }

            CargarTenisDePrueba();
        }

        private void CargarTenisDePrueba()
        {
            _todosLosProductos.Clear();
            Productos.Clear();

            _todosLosProductos.Add(new ProductoTenis
            {
                Title = "Tenis Running Pro",
                Price = 1499,
                Images = new List<string> { "https://placehold.co/400x400?text=Running+Pro" },
                FechaAlta = DateTime.Today.AddDays(-1)
            });

            _todosLosProductos.Add(new ProductoTenis
            {
                Title = "Tenis Casual Street",
                Price = 999,
                Images = new List<string> { "https://placehold.co/400x400?text=Casual+Street" },
                FechaAlta = DateTime.Today.AddDays(-3)
            });

            _todosLosProductos.Add(new ProductoTenis
            {
                Title = "Tenis Basket Pro",
                Price = 1899,
                Images = new List<string> { "https://placehold.co/400x400?text=Basket+Pro" },
                FechaAlta = DateTime.Today.AddDays(-7)
            });

            foreach (var p in _todosLosProductos)
            {
                Productos.Add(p);
            }
        }

        // Buscador
        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            var filtro = e.NewTextValue?.Trim() ?? string.Empty;

            Productos.Clear();

            IEnumerable<ProductoTenis> listaFiltrada;

            if (string.IsNullOrEmpty(filtro))
            {
                listaFiltrada = _todosLosProductos;
            }
            else
            {
                listaFiltrada = _todosLosProductos
                    .Where(p => p.Title.Contains(filtro, StringComparison.OrdinalIgnoreCase));
            }

            foreach (var p in listaFiltrada)
            {
                Productos.Add(p);
            }
        }
    }
}
