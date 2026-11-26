using System.Collections.Generic;
using UnityEngine;

public class DeckRuntime
{
    readonly List<CardData> drawPile = new List<CardData>();
    readonly List<CardData> discardPile = new List<CardData>();
    readonly List<CardData> exhaustPile = new List<CardData>();

    public int DrawCount => drawPile.Count;
    public int DiscardCount => discardPile.Count;
    public int ExhaustCount => exhaustPile.Count;

    public void Setup(List<CardData> sourceDeck)
    {
        drawPile.Clear();
        discardPile.Clear();
        exhaustPile.Clear();
        foreach (var card in sourceDeck)
        {
            drawPile.Add(card.Clone());
        }
        Shuffle(drawPile);
    }

    public CardData Draw()
    {
        if (drawPile.Count == 0)
        {
            if (discardPile.Count == 0)
            {
                return null;
            }

            drawPile.AddRange(discardPile);
            discardPile.Clear();
            Shuffle(drawPile);
        }

        var card = drawPile[0];
        drawPile.RemoveAt(0);
        return card;
    }

    public void Discard(CardData card)
    {
        if (card != null)
        {
            discardPile.Add(card);
        }
    }

    public void Exhaust(CardData card)
    {
        if (card != null)
        {
            exhaustPile.Add(card);
        }
    }

    public void MovePlayedCard(CardData card)
    {
        if (card == null)
        {
            return;
        }

        if (card.exhaustOnPlay || card.isTemporary)
        {
            Exhaust(card);
        }
        else
        {
            Discard(card);
        }
    }

    static void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int swapIndex = Random.Range(i, list.Count);
            (list[i], list[swapIndex]) = (list[swapIndex], list[i]);
        }
    }
}
