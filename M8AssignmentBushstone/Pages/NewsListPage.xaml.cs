using M8AssignmentBushstone.Models;
using M8AssignmentBushstone.Services;

namespace M8AssignmentBushstone.Pages;

public partial class NewsListPage : ContentPage
{
    List<Article> ArticleList;
	public NewsListPage(Category category)
	{
        Title = category.Name;
        InitializeComponent();
        GetNews(category.Name);
        ArticleList = new List<Article>();
    }

    private async Task GetNews(string categoryName)
    {
        var apiService = new ApiServices();
        var newsResult = await apiService.GetNews(categoryName);
        foreach (var item in newsResult.Articles)
        {
            ArticleList.Add(item);
        }
        CvNewsInCategory.ItemsSource = ArticleList;
    }

    private void CvNewsInCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedItem = e.CurrentSelection.FirstOrDefault() as Article;
        if (selectedItem == null) return;

        #if WINDOWS
        // Force WinUI to clear the selected container
        if (CvNewsInCategory.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.ListViewBase lv)
            lv.SelectedIndex = -1;
        #endif

        Navigation.PushAsync(new NewsDetailPage(selectedItem));
        ((CollectionView)sender).SelectedItem = null;
    }
}