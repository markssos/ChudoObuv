using System;

namespace ChudoObuv.Models
{
    public class SizeOption
    {
        public int IdSize { get; set; }
        public decimal Size { get; set; }
        public int Available { get; set; }
        public string Display => $"{Size:0.#} — в наличии {Available}";
    }
}
