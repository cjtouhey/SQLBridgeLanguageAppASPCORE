namespace WebApplicationTestSQL;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ConversationLv5")]
public class ConversationModel
{
    [Key]
    public int ConversationId { get; set; }

    public string Title { get; set; } = "";

    // Relationship: one conversation has many questions
    public List<DialogueQuestionModel> Questions { get; set; }
        = new();
}
