using System.Collections.Generic;

public abstract class AbstractOrderData<TRequirement> where TRequirement : AbstractOrderRequirement
{
	public int tier = 1;

	public List<TRequirement> mandatoryRequirements = new List<TRequirement>();

	public List<TRequirement> bonusRequirements = new List<TRequirement>();

	public int baseReward;

	public string dialogText = "";

	public bool isBestOrder;

	public virtual bool IsAccepted()
	{
		GameItem item = ResolveOrderItem();
		if (item == null)
		{
			return false;
		}
		foreach (TRequirement mandatoryRequirement in mandatoryRequirements)
		{
			if (!mandatoryRequirement.IsMet(item))
			{
				return false;
			}
		}
		return true;
	}

	protected abstract GameItem ResolveOrderItem();

	public virtual int GetBaseReward()
	{
		return ApplyRewardModifiers(baseReward);
	}

	protected virtual int ApplyRewardModifiers(int amount)
	{
		return amount;
	}

	public virtual int CountBonusMet(GameItem item)
	{
		if (item == null)
		{
			return 0;
		}
		int num = 0;
		foreach (TRequirement bonusRequirement in bonusRequirements)
		{
			if (bonusRequirement.IsMet(item))
			{
				num++;
			}
		}
		return num;
	}

	public virtual int GetTotalReward(GameItem item)
	{
		if (item == null)
		{
			return 0;
		}
		if (isBestOrder)
		{
			return GetBestOrderReward(item);
		}
		int total = GetBaseReward();
		foreach (TRequirement bonusRequirement in bonusRequirements)
		{
			if (bonusRequirement.IsMet(item))
			{
				total += bonusRequirement.GetReward();
			}
		}
		return total;
	}

	protected virtual int GetBestOrderReward(GameItem item)
	{
		return GetBaseReward();
	}

	public void OnOrderAccepted()
	{
		AwardReward(GetTotalReward(ResolveOrderItem()));
	}

	protected abstract void AwardReward(int amount);
}
