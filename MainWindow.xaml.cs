
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Solitaire36.Models;
using Solitaire36.Services;

namespace Solitaire36;

public partial class MainWindow : Window
{
    private readonly List<CardPile> _piles = Deck.Create();
    private readonly Dictionary<Card, Image> _views = new();
    private readonly CardMovement _move = new();

    private Card? _dragCard;
    private Image? _dragImg;
    private int _sourceIndex;

    private Point _mouseStart;

    private double _oldLeft;
    private double _oldTop;
    private int _oldZIndex;

    private const double CardW = 90;
    private const double CardH = 130;

    private const double StartX = 10;
    private const double StartY = 20;
    private const double SlotW = 25;
    private const double CardStep = 28;

    private const double FoundationX = 10;
    private const double FoundationY = 220;
    private const double FoundationStep = 120;

    public MainWindow()
    {
        InitializeComponent();

        Game.MouseLeftButtonDown += CardDown;
        Game.MouseMove += CardMove;
        Game.MouseLeftButtonUp += CardUp;

        Loaded += (_, _) => ShowCards();
    }

    private void ShowCards()
    {
        Game.Children.Clear();
        _views.Clear();

        for (int i = 0; i < 4; i++)
        {
            var slot = new Border
            {
                Width = CardW,
                Height = CardH,
                BorderBrush = Brushes.Gold,
                BorderThickness = new Thickness(2),
                Background = new SolidColorBrush(
                    Color.FromArgb(35, 255, 255, 255)),
                CornerRadius = new CornerRadius(8),
                IsHitTestVisible = false
            };

            Canvas.SetLeft(slot, FoundationX + i * FoundationStep);
            Canvas.SetTop(slot, FoundationY);
            Panel.SetZIndex(slot, -1);

            Game.Children.Add(slot);
        }

        foreach (CardPile pile in _piles)
        {
            double x = GetPileX(pile.Index);
            double y = GetPileY(pile.Index);

            for (int i = 0; i < pile.Cards.Count; i++)
            {
                Card card = pile.Cards[i];
                Image img = CreateImage(card);

                Canvas.SetLeft(img, x);
                Canvas.SetTop(img, y + i * CardStep);
                Panel.SetZIndex(img, 100 + i);

                Game.Children.Add(img);
                _views[card] = img;
            }
        }
    }

    private Image CreateImage(Card card)
    {
        string path = System.IO.Path.Combine(
            AppContext.BaseDirectory,
            "Images",
            "Cards",
            card.FileName);

        return new Image
        {
            Width = CardW,
            Height = CardH,
            Source = new BitmapImage(new Uri(path)),
            Stretch = Stretch.Fill,
            IsHitTestVisible = false
        };
    }

    private double GetPileX(int index)
    {
        return index >= 36
            ? FoundationX + (index - 36) * FoundationStep
            : StartX + index * SlotW;
    }

    private double GetPileY(int index)
    {
        return index >= 36 ? FoundationY : StartY;
    }

    private int GetPileIndex(Point p)
    {
        if (p.Y >= FoundationY)
        {
            for (int i = 0; i < 4; i++)
            {
                int index = 36 + i;
                CardPile pile = _piles[index];

                double x = GetPileX(index);
                double bottom = FoundationY +
                    Math.Max(0, pile.Cards.Count - 1) * CardStep +
                    CardH;

                if (p.X >= x && p.X <= x + CardW &&
                    p.Y <= bottom)
                    return index;
            }
        }

        int pileIndex = (int)Math.Floor(
            (p.X - StartX) / SlotW);

        if (p.Y >= StartY &&
            pileIndex >= 0 && pileIndex < 36)
            return pileIndex;

        return -1;
    }

    private void CardDown(object sender, MouseButtonEventArgs e)
    {
        Point p = e.GetPosition(Game);
        int index = GetPileIndex(p);

        if (index == -1)
            return;

        CardPile pile = _piles[index];

        if (pile.Cards.Count == 0)
            return;

        Card card = pile.Cards[^1];
        Image img = _views[card];

        //запомнить положение
        _oldLeft = Canvas.GetLeft(img);
        _oldTop = Canvas.GetTop(img);
        _oldZIndex = Panel.GetZIndex(img);

        double y = _oldTop;

        if (p.Y < y || p.Y > y + CardH)
            return;

        _dragCard = card;
        _sourceIndex = index;
        _dragImg = img;
        _mouseStart = p;

        Panel.SetZIndex(_dragImg, 10000);

        Game.CaptureMouse();
        e.Handled = true;
    }

    private void CardMove(object sender, MouseEventArgs e)
    {
        if (_dragImg == null || _dragCard == null)
            return;

        if (e.LeftButton != MouseButtonState.Pressed)
            return;

        Point p = e.GetPosition(Game);

        Canvas.SetLeft(
            _dragImg,
            _oldLeft + p.X - _mouseStart.X);

        Canvas.SetTop(
            _dragImg,
            _oldTop + p.Y - _mouseStart.Y);
    }

    private void CardUp(object sender, MouseButtonEventArgs e)
    {
        if (_dragCard == null || _dragImg == null)
            return;

        Point p = e.GetPosition(Game);
        Game.ReleaseMouseCapture();

        Card card = _dragCard;
        CardPile source = _piles[_sourceIndex];

        int targetIndex = GetPileIndex(p);

        if (targetIndex != -1 && targetIndex != _sourceIndex)
        {
            CardPile target = _piles[targetIndex];

            Card? top = target.Cards.Count > 0
                ? target.Cards[^1]
                : null;

            bool allowed;

            if (targetIndex >= 36 && top == null)
                allowed = card.Rank == 14;
            else
                allowed = _move.CanPlace(card, top);

            if (allowed)
            {
                source.Cards.Remove(card);
                target.Cards.Add(card);

                FinishMove(true);
                e.Handled = true;
                return;
            }
        }

        FinishMove(false);
        e.Handled = true;
    }

    private void FinishMove(bool moved)
    {
        if (!moved && _dragImg != null)
        {
            //сохранённые координаты для возврата
            Canvas.SetLeft(_dragImg, _oldLeft);
            Canvas.SetTop(_dragImg, _oldTop);

            Panel.SetZIndex(_dragImg, _oldZIndex);
        }

        _dragCard = null;
        _dragImg = null;

        if (moved)
            ShowCards();
    }
}
