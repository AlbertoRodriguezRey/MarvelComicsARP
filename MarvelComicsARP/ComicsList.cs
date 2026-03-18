using MarvelComicsARP.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace MarvelComicsARP
{    public class ComicsList
    {
        [JsonProperty("items")]
        public List<Comic> Comics { get; set; }
    }
}
