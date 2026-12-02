using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace GymTracker.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261125142701_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "categories",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_categories", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "routines",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                is_archived = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_routines", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "exercises",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                category_id = table.Column<long>(type: "bigint", nullable: false),
                tracking_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                default_notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_exercises", x => x.id);
                table.ForeignKey(
                    name: "fk_exercises_categories_category_id",
                    column: x => x.category_id,
                    principalTable: "categories",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "workout_sessions",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                workout_date = table.Column<DateOnly>(type: "date", nullable: false),
                routine_id = table.Column<long>(type: "bigint", nullable: true),
                notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_workout_sessions", x => x.id);
                table.ForeignKey(
                    name: "fk_workout_sessions_routines_routine_id",
                    column: x => x.routine_id,
                    principalTable: "routines",
                    principalColumn: "id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "routine_items",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                routine_id = table.Column<long>(type: "bigint", nullable: false),
                exercise_id = table.Column<long>(type: "bigint", nullable: false),
                sort_order = table.Column<int>(type: "integer", nullable: false),
                target_sets = table.Column<int>(type: "integer", nullable: false),
                target_weight_kg = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                target_reps = table.Column<int>(type: "integer", nullable: true),
                target_duration_seconds = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_routine_items", x => x.id);
                table.ForeignKey(
                    name: "fk_routine_items_exercises_exercise_id",
                    column: x => x.exercise_id,
                    principalTable: "exercises",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_routine_items_routines_routine_id",
                    column: x => x.routine_id,
                    principalTable: "routines",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "workout_sets",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                workout_session_id = table.Column<long>(type: "bigint", nullable: false),
                exercise_id = table.Column<long>(type: "bigint", nullable: false),
                set_number = table.Column<int>(type: "integer", nullable: false),
                weight_kg = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                reps = table.Column<int>(type: "integer", nullable: true),
                duration_seconds = table.Column<int>(type: "integer", nullable: true),
                notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_workout_sets", x => x.id);
                table.ForeignKey(
                    name: "fk_workout_sets_exercises_exercise_id",
                    column: x => x.exercise_id,
                    principalTable: "exercises",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_workout_sets_workout_sessions_workout_session_id",
                    column: x => x.workout_session_id,
                    principalTable: "workout_sessions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_categories_name",
            table: "categories",
            column: "name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_exercises_category_id",
            table: "exercises",
            column: "category_id");

        migrationBuilder.CreateIndex(
            name: "ix_exercises_name",
            table: "exercises",
            column: "name");

        migrationBuilder.CreateIndex(
            name: "ix_routine_items_exercise_id",
            table: "routine_items",
            column: "exercise_id");

        migrationBuilder.CreateIndex(
            name: "ix_routine_items_routine_id_sort_order",
            table: "routine_items",
            columns: new[] { "routine_id", "sort_order" });

        migrationBuilder.CreateIndex(
            name: "ix_routines_is_archived",
            table: "routines",
            column: "is_archived");

        migrationBuilder.CreateIndex(
            name: "ix_workout_sessions_routine_id",
            table: "workout_sessions",
            column: "routine_id");

        migrationBuilder.CreateIndex(
            name: "ix_workout_sessions_workout_date",
            table: "workout_sessions",
            column: "workout_date");

        migrationBuilder.CreateIndex(
            name: "ix_workout_sets_exercise_id",
            table: "workout_sets",
            column: "exercise_id");

        migrationBuilder.CreateIndex(
            name: "ix_workout_sets_workout_session_id_set_number",
            table: "workout_sets",
            columns: new[] { "workout_session_id", "set_number" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "routine_items");

        migrationBuilder.DropTable(
            name: "workout_sets");

        migrationBuilder.DropTable(
            name: "exercises");

        migrationBuilder.DropTable(
            name: "workout_sessions");

        migrationBuilder.DropTable(
            name: "categories");

        migrationBuilder.DropTable(
            name: "routines");
    }
}
