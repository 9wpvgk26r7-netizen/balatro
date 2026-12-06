
using System;
using System.Collections.Generic;

namespace balatro
{
    internal class Deck
    {
        public List<Card> cards = new List<Card>();
        public List<Card> drawnCards = new List<Card>();

        public Deck()
        {
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                foreach (Value value in Enum.GetValues(typeof(Value)))
                {
                    Card card = new Card(value, suit);
                    cards.Add(card);
                }
            }
        }

        public Card DrawCard()
        {
            if (cards.Count == 0)
            {
                return null;
            }

            Card card = cards[0];

            cards.Remove(card);
            drawnCards.Add(card);

            return card;
        }
    }
}
