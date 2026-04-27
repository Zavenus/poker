using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace poker
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.NumericUpDown numericBet;
        private System.Windows.Forms.Button btnDeal;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.ListBox lstHand;
        private System.Windows.Forms.Label lblResult;

        private int balance = 1000;

        public Form1()
        {
            InitializeComponent();
        }

        private enum HandRank
        {
            None = 0,
            OnePair = 1,
            TwoPair = 2,
            ThreeOfKind = 3,
            Straight = 4,
            Flush = 6,
            FullHouse = 9,
            FourOfKind = 25,
            StraightFlush = 50,
            RoyalFlush = 250
        }

        private struct Card
        {
            public int Rank; // 2-14 where 14 is Ace
            public int Suit; // 0-3

            public override string ToString()
            {
                string[] suits = new[] { "♣", "♦", "♥", "♠" };
                string rankStr;
                if (Rank == 14) rankStr = "A";
                else if (Rank == 13) rankStr = "K";
                else if (Rank == 12) rankStr = "Q";
                else if (Rank == 11) rankStr = "J";
                else rankStr = Rank.ToString();
                return rankStr + suits[Suit];
            }
        }

        private void btnDeal_Click(object sender, EventArgs e)
        {
            int bet = (int)numericBet.Value;
            if (bet <= 0) return;
            if (bet > balance)
            {
                MessageBox.Show("押注金額超過餘額。");
                return;
            }

            var hand = DealHand();

            lstHand.Items.Clear();
            foreach (var c in hand)
                lstHand.Items.Add(c.ToString());

            var rank = EvaluateHand(hand);

            int odds = (int)rank; // enum values were set to odds

            int payout = bet * odds;

            if (odds > 0)
            {
                balance = balance - bet + payout; // subtract bet, add payout
                lblResult.Text = $"結果: {rank}，賠率 {odds}，中獎金額 {payout}。";
            }
            else
            {
                balance -= bet;
                lblResult.Text = $"結果: {rank}，未中，失去押注 {bet}。";
            }

            lblBalance.Text = $"餘額: {balance}";
        }

        private List<Card> DealHand()
        {
            var deck = new List<Card>();
            for (int s = 0; s < 4; s++)
            for (int r = 2; r <= 14; r++)
                deck.Add(new Card { Rank = r, Suit = s });

            var rnd = new Random();
            for (int i = deck.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                var tmp = deck[i]; deck[i] = deck[j]; deck[j] = tmp;
            }

            return deck.Take(5).ToList();
        }

        private HandRank EvaluateHand(List<Card> hand)
        {
            var ranks = hand.Select(c => c.Rank).OrderBy(r => r).ToList();
            var suits = hand.Select(c => c.Suit).ToList();

            bool flush = suits.Distinct().Count() == 1;

            // handle wheel straight A-2-3-4-5
            var distinctRanks = ranks.Distinct().ToList();
            bool straight = false;
            if (distinctRanks.Count == 5)
            {
                // normal
                if (distinctRanks.Max() - distinctRanks.Min() == 4)
                    straight = true;
                else
                {
                    // check A,2,3,4,5
                    if (distinctRanks.SequenceEqual(new List<int> {2,3,4,5,14}))
                        straight = true;
                }
            }

            var groups = hand.GroupBy(c => c.Rank).Select(g => g.Count()).OrderByDescending(c => c).ToList();

            if (straight && flush)
            {
                // check royal
                if (distinctRanks.Max() == 14 && distinctRanks.Min() == 10)
                    return HandRank.RoyalFlush;
                return HandRank.StraightFlush;
            }

            if (groups[0] == 4) return HandRank.FourOfKind;
            if (groups[0] == 3 && groups.Count > 1 && groups[1] == 2) return HandRank.FullHouse;
            if (flush) return HandRank.Flush;
            if (straight) return HandRank.Straight;
            if (groups[0] == 3) return HandRank.ThreeOfKind;
            if (groups[0] == 2 && groups[1] == 2) return HandRank.TwoPair;
            if (groups[0] == 2) return HandRank.OnePair;
            return HandRank.None;
        }

        private void numericBet_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
