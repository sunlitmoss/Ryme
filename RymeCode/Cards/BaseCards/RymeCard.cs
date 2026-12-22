using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Ryme.RymeCode.Character;
using Ryme.RymeCode.Extensions;
using Ryme.RymeCode.Powers;

namespace Ryme.RymeCode.Cards.BaseCards;

/// <summary>
/// This is the base class for your mod's cards, which is set up to load the card's images from your mod's resources.
/// When creating a card, right click the Cards folder and create a new file with the Custom Card template.
/// This will generate a class that extends this one.
/// You can also just create the class manually; just make sure to inherit from this class.
/// </summary>
[Pool(typeof(RymeCardPool))]
public abstract class RymeCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    CustomCardModel(cost, type, rarity, target)
{

    protected async Task TriggerFrostbiteAOE(int amt)
    {
        foreach (var e in CombatState!.HittableEnemies)
        {
            FrostbitePower? pow = e.GetPower<FrostbitePower>();
            if (pow == null) continue;
            for (var i = amt; i > 0; i--)
                await pow.Trigger(e);
        }
    }
    protected async Task Draw(PlayerChoiceContext choiceContext, int amt) =>
        await CardPileCmd.Draw(choiceContext, amt, Owner);

    protected async Task PowerUp() =>
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
    
    protected async Task Cast() =>
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.PowerUpAnimDelay);
    
    protected async Task Atk(PlayerChoiceContext choiceContext, CardPlay play, int times = 1)
    {
        switch (TargetType)
        {
            case TargetType.AnyEnemy:
                await SingleAtk(choiceContext, play, times);
                break;
            case TargetType.AllEnemies:
                await AoeAtk(choiceContext, play, times);
                break;
            case TargetType.RandomEnemy:
                await RandomAtk(choiceContext, play, times);
                break;
        }
    }

    protected async Task Block(CardPlay play) =>
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
    
    protected async Task AoeAtk(PlayerChoiceContext choiceContext, CardPlay play, int hitCount = 1, string vfx = "vfx/vfx_attack_slash")
    {
        await DamageCmd.Attack(DynamicVars.Damage.IntValue)
            .WithHitCount(hitCount)
            .FromCard(this, play)
            .TargetingAllOpponents(CombatState!)
            .WithHitFx(vfx)
            .Execute(choiceContext);
    }
    protected async Task SingleAtk(PlayerChoiceContext choiceContext, CardPlay play, int hitCount = 1, string vfx = "vfx/vfx_attack_slash")
    {
        ArgumentNullException.ThrowIfNull(play.Target, "play.Target");
        await DamageCmd.Attack(DynamicVars.Damage.IntValue)
            .FromCard(this, play)            
            .WithHitCount(hitCount)
            .Targeting(play.Target)
            .WithHitFx(vfx)
            .Execute(choiceContext);
    }
    
    protected async Task RandomAtk(PlayerChoiceContext choiceContext, CardPlay play, 
        int hitCount = 1, string vfx = "vfx/vfx_attack_slash")
    {
        await DamageCmd.Attack(DynamicVars.Damage.IntValue)
            .WithHitCount(hitCount)
            .FromCard(this, play)
            .TargetingRandomOpponents(CombatState!)
            .WithHitFx(vfx)
            .Execute(choiceContext);
    }
    //Image size:
    //Normal art: 1000x760 (Using 500x380 should also work, it will simply be scaled.)
    //Full art: 606x852
    public override string CustomPortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();
    
    //Smaller variants of card images for efficiency:
    //Smaller variant of fullart: 250x350
    //Smaller variant of normalart: 250x190
    
    //Uses card_portraits/card_name.png as image path. These should be smaller images.
    public override string PortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
    public override string BetaPortraitPath => $"beta/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
}