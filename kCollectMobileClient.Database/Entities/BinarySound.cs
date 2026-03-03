using System.ComponentModel.DataAnnotations;

namespace kCollectMobileClient.Database.Entities;

public class BinarySound
{
    [Key]
    public string Name { get; set; }
    public byte[] Bytes { get; set; }
}
