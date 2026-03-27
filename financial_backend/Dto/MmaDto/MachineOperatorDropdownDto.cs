namespace garmentsiq.Dto
{
    public class MachineOperatorDropdownDto
    {
        public List<DropdownItemDto> Machines { get; set; } = new();
        public List<DropdownItemDto> Operators { get; set; } = new();
    }
}
