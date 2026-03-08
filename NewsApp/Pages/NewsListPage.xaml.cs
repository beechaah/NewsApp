using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class NewsListPage : ContentPage
{
    private string _categoryName;
    private List<Article> _articles = new();

    public NewsListPage(string categoryName)
    {
        InitializeComponent();
        _categoryName = categoryName;
        Title = categoryName;

        LoadArticles();
        CvArticles.SelectionChanged += CvArticles_SelectionChanged;
    }

    private async void LoadArticles()
    {
        var api = new ApiService();
        var result = await api.GetNews(_categoryName);

        _articles = result.Articles;
        CvArticles.ItemsSource = _articles;
    }

    private async void CvArticles_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Article selectedArticle)
        {
            await Navigation.PushAsync(new NewsDetailPage(selectedArticle));
            CvArticles.SelectedItem = null;
        }
    }
}