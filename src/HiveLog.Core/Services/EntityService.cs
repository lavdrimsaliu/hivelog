using HiveLog.Core.Data;
using HiveLog.Core.Models;
using HiveLog.Core.Rules;

namespace HiveLog.Core.Services;

/// <summary>
/// Find, save and delete for one kind of entity. Saving always follows the same steps;
/// subclasses only add their own rules by overriding <see cref="CheckRules"/>.
/// </summary>
public abstract class EntityService<T>(Database database) where T : Entity
{
    protected Database Database { get; } = database;

    protected static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    public Task<T?> FindAsync(int id) => Database.RunAsync(db => db.Set<T>().Find(id));

    /// <summary>Adds the entity when it is new (Id 0), otherwise updates it.</summary>
    /// <exception cref="InvalidInputException">A rule is broken. Nothing was saved.</exception>
    public Task SaveAsync(T entity) => Database.RunAsync(db =>
    {
        var errors = entity.Validate(Today).ToList();
        if (errors.Count == 0)
            errors.AddRange(CheckRules(db, entity));
        if (errors.Count > 0)
            throw new InvalidInputException(errors);

        if (entity.Id == 0)
            db.Add(entity);
        else
            db.Update(entity);
        db.SaveChanges();
    });

    /// <summary>Deletes the entity. The database also deletes everything that belongs to it.</summary>
    public Task DeleteAsync(int id) => Database.RunAsync(db =>
    {
        if (db.Set<T>().Find(id) is not { } entity)
            return;
        db.Remove(entity);
        db.SaveChanges();
    });

    /// <summary>Rules that must look into the database, for example "the code is unique".</summary>
    protected virtual IEnumerable<ValidationError> CheckRules(HiveLogContext db, T entity) => [];
}
