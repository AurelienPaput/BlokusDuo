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

        /// <summary>
        /// Envoie sur la page <see cref="LaunchScreen"/> (préparation de partie).
        /// </summary>
        private async void OnClickedLaunch(object? source, EventArgs args)
        {
            await Navigation.PushAsync(new LaunchScreen());
        }

        /// <summary>
        /// Envoie sur la page <see cref="Rules"/>.
        /// </summary>
        private async void OnClickedRules(object? source, EventArgs args)
        {
            await Navigation.PushAsync(new Rules());
        }

        /// <summary>
        /// Envoie sur la page <see cref="CreditPage"/>.
        /// </summary>
        private async void OnClickedCredits(object? source, EventArgs args)
        {
            await Navigation.PushAsync(new CreditPage());
        }

        /// <summary>
        /// Envoie sur la page <see cref="HistoryPage"/>.
        /// </summary>
        private async void OnClickedHistory(object? source, EventArgs args)
        {
            await Navigation.PushAsync(new HistoryPage());
        } 

        /// <summary>
        /// Envoie sur la page <see cref="SettingsPage"/>.
        /// </summary>
        private async void OnClickedSettings(object? source, EventArgs args)
        {
            await Navigation.PushAsync(new SettingsPage());
        }

        /// <summary>
        /// Envoie sur la page <see cref="PlayPage"/> avec une partie qui avait été commencée mais pas finie.
        /// </summary>
        private async void OnClickedContinue(object? source, EventArgs args)
        {
            bool partiedispo = false;
            JoueurManager tempJM;
            var appShell = (AppShell)Shell.Current;
            if (appShell.Historique.Count == 0)
            {
                BoutonContinuer.WidthRequest = 300; 
                BoutonContinuer.Text = "⊗ Pas de Partie ⊗";
            }
            foreach (GameHistory partie in appShell.Historique)
            {
                tempJM = new JoueurManager(partie.Joueur1, partie.Joueur2);
                if (!tempJM.EstBlocke(partie.plateau))
                {
                    tempJM.ChangerDeJoueur();
                    if (!tempJM.EstBlocke(partie.plateau))
                    {
                        partiedispo = true;
                        Plateau tempPlat = partie.plateau;
                        appShell.SupprimerPartie(partie);
                        await Navigation.PushAsync(new PlayPage(partie));
                        break;


                        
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
