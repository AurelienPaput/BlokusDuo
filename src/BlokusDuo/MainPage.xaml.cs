using BlokusLibrary;
using Persistance;

namespace BlokusDuo
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnClickedLaunch(object? source, EventArgs args)
        {
            await Navigation.PushAsync(new LaunchScreen());
        }

        private async void OnClickedRules(object? source, EventArgs args)
        {
            await Navigation.PushAsync(new Rules());
        }

        private async void OnClickedCredits(object? source, EventArgs args)
        {
            await Navigation.PushAsync(new CreditPage());
        }

        private async void OnClickedHistory(object? source, EventArgs args)
        {
            await Navigation.PushAsync(new HistoryPage());
        } 

        private async void OnClickedSettings(object? source, EventArgs args)
        {
            await Navigation.PushAsync(new SettingsPage());
        }

        private async void OnClickedContinue(object? source, EventArgs args)
        {
            bool partiedispo = false;
            ChargementStub chargement = new ChargementStub();
            List<GameHistory> historique = chargement.ChargementGameHistory();
            JoueurManager tempJM;
            if (historique.Count == 0)
            {
                BoutonContinuer.WidthRequest = 300; 
                BoutonContinuer.Text = "⊗ Pas de Partie ⊗";
            }
            historique.Reverse();
            foreach (GameHistory partie in historique)
            {
                tempJM = new JoueurManager(partie.Joueur1, partie.Joueur2);
                if (!tempJM.EstBlocke(partie.plateau))
                {
                    tempJM.ChangerDeJoueur();
                    if (!tempJM.EstBlocke(partie.plateau))
                    {
                        partiedispo = true;
                        Plateau tempPlat = partie.plateau;
                        
                        if (tempJM.Joueur1.Inventaire.Count > partie.Joueur2.Inventaire.Count)
                        {
                            await Navigation.PushAsync(new PlayPage(tempJM.Joueur1, tempJM.Joueur2, tempPlat));
                            break;
                        }
                        else
                        {
                            await Navigation.PushAsync(new PlayPage(tempJM.Joueur2, tempJM.Joueur1, tempPlat));
                            break;
                        }

                        
                    }
                    
                }
            }
            if(partiedispo == false)
            {
                BoutonContinuer.WidthRequest = 300;
                BoutonContinuer.Text = "⊗ Pas de Partie ⊗";
            }
        }

        
    }
}
