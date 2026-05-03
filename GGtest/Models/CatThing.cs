namespace GGtest.Models;

public class CatThing {
    public string Breed { get; set; } = "ragdoll";
    public int Age { get; set; } = 5;
    
    public override string ToString() {
        return $"{Breed} {Age}";
    }
}