using HouseLibrary;

namespace HouseApp;

public partial class PrototypeForm : Form
{
    private readonly List<House> _houses;

    public PrototypeForm() : this(new List<House>())
    {
    }

    public PrototypeForm(List<House> houses)
    {
        _houses = houses ?? throw new ArgumentNullException(nameof(houses));
        InitializeComponent();
        for (int i = 0; i < _houses.Count; i++)
        {
            housesList.Items.Add(GetHouseLabel(i));
        }

        if (_houses.Count > 0)
        {
            housesList.SelectedIndex = 0;
        }
    }

    private string GetHouseLabel(int index) => $"№{index + 1} · {_houses[index].Name}";

    private void HousesList_SelectedIndexChanged(object? sender, EventArgs e)
    {
        int index = housesList.SelectedIndex;
        copyButton.Enabled = index >= 0;
        addressBox.Enabled = index >= 0;
        saveAddressButton.Enabled = index >= 0;
        if (index < 0)
        {
            addressBox.Clear();
            detailsBox.Clear();
            return;
        }

        House house = _houses[index];
        addressBox.Text = house.Address;
        detailsBox.Lines = new[]
        {
            $"Фундамент: {house.Foundation}",
            $"Стіни: {house.Walls}",
            $"Дах: {house.Roof}",
            $"Вікна: {house.Windows}",
            $"Комунікації: {house.Utilities}",
            $"Оздоблення: {house.Finish}"
        };
    }

    private void CopyButton_Click(object? sender, EventArgs e)
    {
        int sourceIndex = housesList.SelectedIndex;
        if (sourceIndex < 0)
        {
            return;
        }

        IHousePrototype prototype = _houses[sourceIndex];
        int count = (int)copyCount.Value;
        housesList.BeginUpdate();
        try
        {
            for (int i = 0; i < count; i++)
            {
                _houses.Add(prototype.Clone());
                housesList.Items.Add(GetHouseLabel(_houses.Count - 1));
            }
        }
        finally
        {
            housesList.EndUpdate();
        }

        resultLabel.Text = $"Створено копій: {count}. Джерело: будинок №{sourceIndex + 1}. Усього: {_houses.Count}.";
    }

    private void SaveAddressButton_Click(object? sender, EventArgs e)
    {
        int index = housesList.SelectedIndex;
        if (index < 0)
        {
            return;
        }

        _houses[index].Address = addressBox.Text.Trim();
        addressBox.Text = _houses[index].Address;
        resultLabel.Text = $"Адресу будинку №{index + 1} збережено.";
    }
}
