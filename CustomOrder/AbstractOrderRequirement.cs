public abstract class AbstractOrderRequirement
{
	public int value;

	public string id;

	public int reward;

	public bool isMustBeLargerThan = true;

	public virtual bool IsMet(GameItem item)
	{
		if (item == null || !IsValidItem(item))
		{
			return false;
		}
		int currentValue = GetItemValue(item, id);
		return IsMetValue(item, currentValue);
	}

	protected abstract bool IsValidItem(GameItem item);

	protected virtual int GetItemValue(GameItem item, string tagId)
	{
		return item.GetTagReadonly(tagId).GetInt();
	}

	protected virtual bool IsMetValue(GameItem item, int currentValue)
	{
		if (isMustBeLargerThan)
		{
			return currentValue > value;
		}
		return currentValue < value;
	}

	public virtual string GetCompareSymbol()
	{
		if (isMustBeLargerThan)
		{
			return ">";
		}
		return "<";
	}

	public virtual bool IsFlag()
	{
		return false;
	}

	public virtual string GetDisplayName()
	{
		return id + " " + GetCompareSymbol() + " " + value;
	}

	public int GetReward()
	{
		return ApplyRewardModifiers(reward);
	}

	protected virtual int ApplyRewardModifiers(int amount)
	{
		return amount;
	}
}
