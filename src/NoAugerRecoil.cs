using HarmonyLib;

public class NoAugerRecoilMod : IModApi
{
    public void InitMod(Mod modInstance)
    {
        new Harmony("noaugerrecoil.client").PatchAll();
    }
}

[HarmonyPatch(typeof(EntityPlayerLocal), "OnFired")]
static class EntityPlayerLocalOnFiredPatch
{
    [HarmonyPrefix]
    static bool Prefix(EntityPlayerLocal __instance)
    {
        var heldItem = __instance.inventory?.holdingItemItemValue;
        var itemName = heldItem?.ItemClass?.GetItemName();
        if (itemName != "meleeToolPickT3Auger" && itemName != "meleeToolAxeT3Chainsaw")
            return true;

        var avatar = __instance.emodel?.avatarController;
        if (avatar != null)
            avatar.StartAnimationFiring();
        return false;
    }
}
