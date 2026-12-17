using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymTracker.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261215202225_AddMultiUserSupport : Migration
{
    private const long DefaultBackfillUserId = 2L;

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_exercises_name",
            table: "exercises");

        migrationBuilder.DropIndex(
            name: "ix_categories_name",
            table: "categories");

        migrationBuilder.AddColumn<long>(
            name: "user_id",
            table: "workout_sessions",
            type: "bigint",
            nullable: false,
            defaultValue: DefaultBackfillUserId);

        migrationBuilder.AddColumn<long>(
            name: "user_id",
            table: "routines",
            type: "bigint",
            nullable: false,
            defaultValue: DefaultBackfillUserId);

        migrationBuilder.AlterColumn<string>(
            name: "tracking_type",
            table: "exercises",
            type: "character varying(50)",
            maxLength: 50,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(32)",
            oldMaxLength: 32);

        migrationBuilder.AlterColumn<string>(
            name: "default_notes",
            table: "exercises",
            type: "character varying(2000)",
            maxLength: 2000,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "character varying(1000)",
            oldMaxLength: 1000,
            oldNullable: true);

        migrationBuilder.AddColumn<long>(
            name: "user_id",
            table: "exercises",
            type: "bigint",
            nullable: false,
            defaultValue: DefaultBackfillUserId);

        migrationBuilder.AddColumn<long>(
            name: "user_id",
            table: "categories",
            type: "bigint",
            nullable: false,
            defaultValue: DefaultBackfillUserId);

        migrationBuilder.Sql(
            $"""
            UPDATE workout_sessions SET user_id = {DefaultBackfillUserId} WHERE user_id <> {DefaultBackfillUserId};
            UPDATE routines SET user_id = {DefaultBackfillUserId} WHERE user_id <> {DefaultBackfillUserId};
            UPDATE exercises SET user_id = {DefaultBackfillUserId} WHERE user_id <> {DefaultBackfillUserId};
            UPDATE categories SET user_id = {DefaultBackfillUserId} WHERE user_id <> {DefaultBackfillUserId};
            """);

        migrationBuilder.CreateIndex(
            name: "ix_workout_sessions_user_id",
            table: "workout_sessions",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_routines_user_id",
            table: "routines",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_exercises_user_id",
            table: "exercises",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_categories_user_id",
            table: "categories",
            column: "user_id");

        migrationBuilder.AddForeignKey(
            name: "fk_categories_users_user_id",
            table: "categories",
            column: "user_id",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_exercises_users_user_id",
            table: "exercises",
            column: "user_id",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_routines_users_user_id",
            table: "routines",
            column: "user_id",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_workout_sessions_users_user_id",
            table: "workout_sessions",
            column: "user_id",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_categories_users_user_id",
            table: "categories");

        migrationBuilder.DropForeignKey(
            name: "fk_exercises_users_user_id",
            table: "exercises");

        migrationBuilder.DropForeignKey(
            name: "fk_routines_users_user_id",
            table: "routines");

        migrationBuilder.DropForeignKey(
            name: "fk_workout_sessions_users_user_id",
            table: "workout_sessions");

        migrationBuilder.DropIndex(
            name: "ix_workout_sessions_user_id",
            table: "workout_sessions");

        migrationBuilder.DropIndex(
            name: "ix_routines_user_id",
            table: "routines");

        migrationBuilder.DropIndex(
            name: "ix_exercises_user_id",
            table: "exercises");

        migrationBuilder.DropIndex(
            name: "ix_categories_user_id",
            table: "categories");

        migrationBuilder.DropColumn(
            name: "user_id",
            table: "workout_sessions");

        migrationBuilder.DropColumn(
            name: "user_id",
            table: "routines");

        migrationBuilder.DropColumn(
            name: "user_id",
            table: "exercises");

        migrationBuilder.DropColumn(
            name: "user_id",
            table: "categories");

        migrationBuilder.AlterColumn<string>(
            name: "tracking_type",
            table: "exercises",
            type: "character varying(32)",
            maxLength: 32,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(50)",
            oldMaxLength: 50);

        migrationBuilder.AlterColumn<string>(
            name: "default_notes",
            table: "exercises",
            type: "character varying(1000)",
            maxLength: 1000,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "character varying(2000)",
            oldMaxLength: 2000,
            oldNullable: true);

        migrationBuilder.CreateIndex(
            name: "ix_exercises_name",
            table: "exercises",
            column: "name");

        migrationBuilder.CreateIndex(
            name: "ix_categories_name",
            table: "categories",
            column: "name",
            unique: true);
    }
}