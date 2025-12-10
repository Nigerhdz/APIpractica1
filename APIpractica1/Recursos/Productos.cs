using System;
using System.Collections.Generic;

namespace APIpractica1.Recursos
{
    // Producto de tenis / zapatos
    public class ProductoTenis
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<string> Images { get; set; } = new();

        // Fecha interna que asignamos nosotros (la API no la trae)
        public DateTime FechaAlta { get; set; } = DateTime.Now;

        // URL de la imagen principal
        public string ImageUrl
        {
            get
            {
                if (Images != null && Images.Count > 0)
                    return Images[0];

                return "https://placehold.co/400x400?text=Sin+Imagen";
            }
        }

        // Texto de precio
        public string PriceText => $"Precio: ${Price:F2} USD";

        // Texto de fecha
        public string FechaText => FechaAlta.ToString("dd/MM/yyyy");
    }
}
