using HouseLibrary;

namespace HouseApp;

public partial class MainForm : Form
{
    private ConstructionDirector? _director;
    private readonly List<House> _houses = new List<House>();

    public MainForm()
    {
        InitializeComponent();
        configurationBox.SelectedIndex = 0;
    }

    private void StartButton_Click(object? sender, EventArgs e)
    {
        IHouseBuilder builder = configurationBox.SelectedIndex == 0
            ? new WoodenHouseBuilder()
            : new BrickHouseBuilder();
        _director = new ConstructionDirector(builder);
        stepsView.Items.Clear();
        progressBar.Value = 0;
        statusLabel.Text = "Виконано 0 з 6 етапів. Натисніть «Наступний крок».";
        nextButton.Enabled = true;
    }

    private void NextButton_Click(object? sender, EventArgs e)
    {
        if (_director == null || _director.CompletedSteps == ConstructionDirector.TotalSteps)
        {
            return;
        }

        (string name, string detail) = _director.BuildNextStep();
        int count = _director.CompletedSteps;
        var row = new ListViewItem(count.ToString());
        row.SubItems.Add(name);
        row.SubItems.Add(detail);
        stepsView.Items.Add(row);
        progressBar.Value = count;
        statusLabel.Text = $"Виконано {count} з {ConstructionDirector.TotalSteps} етапів.";

        if (count == ConstructionDirector.TotalSteps)
        {
            House house = _director.GetResult();
            _houses.Add(house);
            prototypesButton.Enabled = true;
            statusLabel.Text = $"{house.Name} готовий. Виконано всі {count} етапів.";
            nextButton.Enabled = false;
        }
    }

    private void PrototypesButton_Click(object? sender, EventArgs e)
    {
        using var form = new PrototypeForm(_houses);
        form.ShowDialog(this);
    }

    private void ConfigurationBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        _director = null;
        stepsView.Items.Clear();
        progressBar.Value = 0;
        nextButton.Enabled = false;
        statusLabel.Text = "Натисніть «Почати» для вибраної конфігурації.";
    }

    private void MainForm_Load(object sender, EventArgs e)
    {

    }
}
