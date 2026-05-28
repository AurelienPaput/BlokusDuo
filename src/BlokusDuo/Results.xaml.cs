using BlokusLibrary;

namespace BlokusDuo;

public partial class Results : ContentPage
{
    //public JoueurManager joueurManager { get; private set; }
    public Plateau plateau {get; private set; }
    public Humain J1 { get; private set; }
    public Humain J2 { get; private set; }

    public Joueur JGagnant { get; private set; }

    private Dictionary<int, Button> _boutonsPiecesOrange = new();
    private Dictionary<int, Button> _boutonsPiecesViolet = new();

    public Results()
	{
        InitializeComponent();

        //joueurManager = JM;
        J1 = new(1);
        J2 = new(2);
        plateau = new();
        JGagnant = Gagnant(J1,J2);

        BindingContext = this;
        BuildAffichage(GridPiecesOrange, J1);
        BuildAffichage(GridPiecesViolet, J2);
        BuildPlateau();

	}

    public async void OnAccueilClicked(object? source, EventArgs args)
	{
        await Navigation.PopToRootAsync();
    }
    private Joueur Gagnant(Joueur J1, Joueur J2)
    {
        if (J1.Score >= J2.Score) 
            return J1;
        return J2;
    }
    private void BuildPlateau()
    {
        for (int row = 0; row < 14; row++)
            for (int col = 0; col < 14; col++)
            {
                var cell = plateau.Cells.First(c => c.Row == row && c.Column == col);

                var box = new BoxView();
                box.SetBinding(BoxView.ColorProperty, new Binding("Value", converter: new CelluleColorConverter()));
                box.BindingContext = cell;

                Grid.SetRow(box, col);
                Grid.SetColumn(box, row);
                PlateauGrid.Children.Add(box);
            }
    }

    private void BuildAffichage(Grid grid, Humain joueur)
    {
        int nbLignes = (int)(joueur.Inventaire.Count / 3.0);
        for (int i = 0; i < nbLignes; i++)
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });

        for (int i = 0; i < joueur.Inventaire.Count; i++)
        {
            int row = i / 3;
            int col = i % 3;
            var btn = new Button();
            btn.SetBinding(Button.ImageSourceProperty,
                new Binding(".", converter: new ImageInButtonConverter()));
            btn.BindingContext = joueur.Inventaire[i];
            Grid.SetRow(btn, row);
            Grid.SetColumn(btn, col);
            grid.Children.Add(btn);


            if (joueur.Couleur == 1)
                _boutonsPiecesOrange[joueur.Inventaire[i].Id] = btn;
            else
                _boutonsPiecesViolet[joueur.Inventaire[i].Id] = btn;
        }
    }
}