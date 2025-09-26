using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class VariantRepository : GenericDbRepository<Variant>
{
    private const string InsertQuery = @"
        INSERT INTO variant 
        (is_dynamic_version_in_footer, use_ajax_for_tests_page, use_frame_for_new_project, use_new_tab_for_new_project, 
         use_geolocation_for_new_project, use_alert_for_new_project, grammar_mistake_on_save_project, grammar_mistake_on_save_test) 
        VALUES 
        (@is_dynamic_version_in_footer, @use_ajax_for_tests_page, @use_frame_for_new_project, @use_new_tab_for_new_project, 
         @use_geolocation_for_new_project, @use_alert_for_new_project, @grammar_mistake_on_save_project, @grammar_mistake_on_save_test)";

    private const string UpdateQuery = @"
        UPDATE variant 
        SET is_dynamic_version_in_footer=@is_dynamic_version_in_footer, use_ajax_for_tests_page=@use_ajax_for_tests_page, 
            use_frame_for_new_project=@use_frame_for_new_project, use_new_tab_for_new_project=@use_new_tab_for_new_project, 
            use_geolocation_for_new_project=@use_geolocation_for_new_project, use_alert_for_new_project=@use_alert_for_new_project, 
            grammar_mistake_on_save_project=@grammar_mistake_on_save_project, grammar_mistake_on_save_test=@grammar_mistake_on_save_test 
        WHERE id=@id";

    private const string DeleteQuery = "DELETE FROM variant WHERE id=@id";
    private const string GetByIdQuery = "SELECT * FROM variant WHERE id=@id";
    private const string GetAllQuery = "SELECT * FROM variant";

    public override void Create(Variant entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(InsertQuery, conn);
        AddParameters(cmd, entity);
        cmd.ExecuteNonQuery();
    }

    public override Variant? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public override IEnumerable<Variant> GetAll()
    {
        var list = new List<Variant>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetAllQuery, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) list.Add(Map(reader));
        return list;
    }

    public override void Update(Variant entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(UpdateQuery, conn);
        cmd.Parameters.AddWithValue("@id", entity.Id);
        AddParameters(cmd, entity);
        cmd.ExecuteNonQuery();
    }

    public override void Delete(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(DeleteQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private void AddParameters(MySqlCommand cmd, Variant entity)
    {
        cmd.Parameters.AddWithValue("@is_dynamic_version_in_footer", entity.IsDynamicVersionInFooter);
        cmd.Parameters.AddWithValue("@use_ajax_for_tests_page", entity.UseAjaxForTestsPage);
        cmd.Parameters.AddWithValue("@use_frame_for_new_project", entity.UseFrameForNewProject);
        cmd.Parameters.AddWithValue("@use_new_tab_for_new_project", entity.UseNewTabForNewProject);
        cmd.Parameters.AddWithValue("@use_geolocation_for_new_project", entity.UseGeolocationForNewProject);
        cmd.Parameters.AddWithValue("@use_alert_for_new_project", entity.UseAlertForNewProject);
        cmd.Parameters.AddWithValue("@grammar_mistake_on_save_project", entity.GrammarMistakeOnSaveProject);
        cmd.Parameters.AddWithValue("@grammar_mistake_on_save_test", entity.GrammarMistakeOnSaveTest);
    }

    protected override Variant Map(IDataReader reader)
    {
        return new Variant
        {
            Id = Convert.ToInt32(reader["id"]),
            IsDynamicVersionInFooter = Convert.ToBoolean(reader["is_dynamic_version_in_footer"]),
            UseAjaxForTestsPage = Convert.ToBoolean(reader["use_ajax_for_tests_page"]),
            UseFrameForNewProject = Convert.ToBoolean(reader["use_frame_for_new_project"]),
            UseNewTabForNewProject = Convert.ToBoolean(reader["use_new_tab_for_new_project"]),
            UseGeolocationForNewProject = Convert.ToBoolean(reader["use_geolocation_for_new_project"]),
            UseAlertForNewProject = Convert.ToBoolean(reader["use_alert_for_new_project"]),
            GrammarMistakeOnSaveProject = Convert.ToBoolean(reader["grammar_mistake_on_save_project"]),
            GrammarMistakeOnSaveTest = Convert.ToBoolean(reader["grammar_mistake_on_save_test"])
        };
    }
}