using System;
namespace BlackJackLib;

public class Card 
{
	public string _suit;
	public string _rank;
	public int _value; 



	public Card()
	{
	}

    public string Suit { get; set; }
    public string Rank { get; set; }
    public int Value { get; set; }


    public int GetValue() => _value;
	
}
