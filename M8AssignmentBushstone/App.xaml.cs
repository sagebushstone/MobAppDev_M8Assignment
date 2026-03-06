using M8AssignmentBushstone.Pages;

namespace M8AssignmentBushstone
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new NewsHomePage());
        }
    }
}
