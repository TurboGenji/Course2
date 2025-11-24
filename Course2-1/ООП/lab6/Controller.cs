class GroupController
{
    private FocusGroup _group;
    public GroupController(FocusGroup group)
    { this._group = group; }

    public int TotalCount()
    {
        return _group.container.Length;
    }
    public int TotalProgrammersCount()
    {
        return _group.INeedToFixPrinter().Length;
    }
}