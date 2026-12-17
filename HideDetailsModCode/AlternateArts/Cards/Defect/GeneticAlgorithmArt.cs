
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace HideDetailsMod.HideDetailsModCode.AlternateArts.Cards.Defect;

public class GeneticAlgorithmArt : AlternateCardArt<GeneticAlgorithm>
{
    static CardImg WithSouldpower { get; } = new("defect/genetic_algorithm_souls_power");


    public override CardImg? Get(GeneticAlgorithm card)
    {
        if (card.Enchantment == null || card.Enchantment is not SoulsPower) return null;

        return WithSouldpower;
    }

}
