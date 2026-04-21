using Android.App;
using BlackJacklib;

namespace jackpot_group_11;

public partial class GameScreen : ContentPage
{
	private GameManager _gameManager;
	public GameScreen()
	{
		InitializeComponent();

		_gameManager = new GameManager();
		UpdateUI();
	}

    //place bet
    private async void OnPlaceBetClicked(object sender, EventArgs e)
    {
        try
        {
            if (double.TryParse(_entBet.Text, out double betAmount))
            {
                // Logic delegation to the player class 
                _gameManager.Player.PlaceBet(betAmount);
                UpdateUI();
            }
            else
            {
                throw new Exception("Please enter a valid numerical bet amount.");
            }
        }
        catch (Exception ex)
        {
            // UI feedback using DisplayAlert 
            await DisplayAlert("Betting Error", ex.Message, "OK");
        }
    }

    // starts new round
    private async void OnStartClicked(object sender, EventArgs e)
    {
        try
        {
            _gameManager.StartRound();
            UpdateUI();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Game Error", ex.Message, "OK");
        }
    }

    // hit action
    private async void OnHitClicked(object sender, EventArgs e)
    {
        try
        {
            _gameManager.DealCardToPlayer();
            UpdateUI();

            // Logic check for bust would happen in GameManager
            if (_gameManager.Player.CalculateScore() > 21)
            {
                await DisplayAlert("Bust!", "You went over 21.", "OK");
                _gameManager.EndRound();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Action Error", ex.Message, "OK");
        }
    }

    // stand action
    private async void OnStandClicked(object sender, EventArgs e)
    {
        try
        {
            // Dealer revealing hand and following fixed rules [7]
            _gameManager.Dealer.PlayTurn(_gameManager.Deck);

            string result = _gameManager.CheckWinner();
            UpdateUI();

            await DisplayAlert("Round Over", result, "OK");
            _gameManager.EndRound();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");


        }
    }

    // takes yo back to main menu
    private async void OnExitClicked(object sender, EventArgs e)
    {
        try
        {
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Navigation Error", ex.Message, "OK");
        }
    }


    //refreshes UI elements from logic state
    private void UpdateUI()
    {
        // Update labels and current game state
        _lblPlayerBalance.Text = $"Player balance: ${_gameManager.Player.Balance}";
        _lblCurrentBet.Text = $"Current bet: ${_gameManager.Player.CurrentBet}";

        _lblPlayerScore.Text = $"Score: {_gameManager.Player.CalculateScore()}";
        _lblDealerScore.Text = $"Score: {_gameManager.Dealer.CalculateScore()}";

        
    }

}