using IdeaPicker.Models;

namespace IdeaPicker;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        Title = "Idea Picker";
        
        Load();
    }

    private void Load()
    {
        lstData.ItemsSource = App.IdeaList.GetIdeas();
    }

    private void BtnAdd_OnClicked(object sender, EventArgs e)
    {
        var newIdea = new Idea();
        newIdea.Description = txtInput.Text;
        
        App.IdeaList.SaveIdea(newIdea);

        txtInput.Text = "";
        Load();
    }
    
    private void Delete_OnClicked(object sender, EventArgs e)
    {
        var menuItem = sender as MenuItem;
        var idea = menuItem?.BindingContext as Idea;
        if (idea != null)
        {
            App.IdeaList.DeleteIdea(idea);
            Load();
        }
    }

    private void BtnDeleteAll_OnClicked(object sender, EventArgs e)
    {
        App.IdeaList.DeleteAllIdeas();
        Load();
    }

    private async void BtnPick_OnClicked(object sender, EventArgs e)
    {
        try
        {
            Random random = new Random();
            List<Idea> ideas = App.IdeaList.GetIdeas();
            Idea selectedIdea = ideas[random.Next(ideas.Count)];
            await DisplayAlert("", $"Your randomly picked idea is: {selectedIdea.Description}", "Ok");
        }
        catch
        {
            await DisplayAlert("", "You have not entered any ideas yet", "Ok");
        }
    }
}