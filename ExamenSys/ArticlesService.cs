using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ExamenSys;

public class ArticleService
{
    private readonly HttpClient client = new HttpClient();
    private readonly string url;

    public ArticleService(string baseUrl)
    {
        url = baseUrl;
    }

    public async Task<List<Article>> GetAll()
    {
        var json = await client.GetStringAsync($"{url}/articles");
        return JsonConvert.DeserializeObject<List<Article>>(json);
    }

    public async Task<Article> GetById(int id)
    {
        var json = await client.GetStringAsync($"{url}/articles/{id}");
        return JsonConvert.DeserializeObject<Article>(json);
    }

    public async Task<List<Article>> Search(string field, string value)
    {
        var json = await client.GetStringAsync($"{url}/articles?{field}={value}");
        return JsonConvert.DeserializeObject<List<Article>>(json);
    }

    public async Task<int?> AddArticle(Article article)
    {
        var json = JsonConvert.SerializeObject(article);
        var data = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await client.PostAsync($"{url}/articles", data);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadAsStringAsync();
            var createdArticle = JsonConvert.DeserializeObject<Article>(result);
            return createdArticle?.Id;
        }

        return null;
    }
}
