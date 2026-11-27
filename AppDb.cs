namespace WebApplicationTestSQL;
using Microsoft.EntityFrameworkCore;

public class AppDb(DbContextOptions<AppDb> options)
    : DbContext(options)
{
    public DbSet<ConversationModel> Conversations
        => Set<ConversationModel>();

    public DbSet<DialogueQuestionModel> Questions
        => Set<DialogueQuestionModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConversationModel>()
            .HasMany(c => c.Questions)
            .WithOne(q => q.Conversation)
            .HasForeignKey(q => q.ConversationId);
    }
}