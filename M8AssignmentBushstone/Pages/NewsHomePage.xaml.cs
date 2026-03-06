using M8AssignmentBushstone.Models;
using M8AssignmentBushstone.Services;

namespace M8AssignmentBushstone.Pages;

public partial class NewsHomePage : ContentPage
{
    public List<Article> ArticleList;
    public List<Category> CategoryList = new List<Category>()
    {
        new Category(){Name="World", ImageUrl = "world.png"},
        new Category(){Name = "Nation" , ImageUrl="nation.png"},
        new Category(){Name = "Business" , ImageUrl="business.png"},
        new Category(){Name = "Technology" , ImageUrl="technology.png"},
        new Category(){Name = "Entertainment", ImageUrl = "entertainment.png"},
        new Category(){Name = "Sports" , ImageUrl="sports.png"},
        new Category(){Name = "Science", ImageUrl= "science.png"},
        new Category(){Name = "Health", ImageUrl="health.png"}
    };
    public NewsHomePage()
	{
		InitializeComponent();
        GetNews();
        ArticleList = new List<Article>();
        CVCategories.ItemsSource = CategoryList;
	}

    private async Task GetNews()
    {
        var apiService = new ApiServices();
        var newsResult = await apiService.GetNews("general");
        foreach (var item in newsResult.Articles)
        {
            ArticleList.Add(item);
        }
        CvNews.ItemsSource = ArticleList;
    }

    private void CVCategories_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedItem = e.CurrentSelection.FirstOrDefault() as Category;
        if (selectedItem == null) return;

        #if WINDOWS
            // Force WinUI to clear the selected container
            if (CVCategories.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.ListViewBase lv)
                lv.SelectedIndex = -1;
        #endif

        Navigation.PushAsync(new NewsListPage(selectedItem));
        ((CollectionView)sender).SelectedItem = null;
    }

    private void CvNews_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedItem = e.CurrentSelection.FirstOrDefault() as Article;
        if (selectedItem == null) return;

        #if WINDOWS
            // Force WinUI to clear the selected container
            if (CvNews.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.ListViewBase lv)
                lv.SelectedIndex = -1;
        #endif

        Navigation.PushAsync(new NewsDetailPage(selectedItem));
        ((CollectionView)sender).SelectedItem = null;
    }
}