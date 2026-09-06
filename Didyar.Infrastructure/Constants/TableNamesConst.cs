namespace Didyar.Infrastructure.Constants;

public class TableNamesConst
{
	#region Identity
	public const string AspNetRoleClaimsTable = "RoleClaim";
	public const string AspNetRolesTable = "Role";
	public const string AspNetUserClaimsTable = "UserClaim";
	public const string AspNetUsersTable = "User";
	public const string AspNetUserLoginsTable = "UserLogin";
	public const string AspNetUserRolesTable = "UserRole";
	public const string AspNetUserToeknsTable = "UserToken";
	public const string Company = "Company";
	public const string Person = "Person";
	public const string PersonPhoto = "PersonPhoto";
	public const string Menu = "Menu";
	public const string MenuAction = "MenuAction";
	public const string RolePermission = "RolePermission";
	public const string UserPermission = "UserPermission";
	public const string Setting = "Setting";
	#endregion

	#region Core
	public const string Camera = "Camera";
	public const string CameraRegion = "CameraRegion";
	public const string Gate = "Gate";
	public const string Object = "Object";
	public const string Vehicle = "Vehicle";
	public const string Province = "Province";
	public const string ProvincePlaqueCode = "ProvincePlaqueCode";
	public const string PlaqueType = "PlaqueType";
	#endregion

	#region Data
	public const string PlaqueDetection = "PlaqueDetection";
	public const string FaceRecognition = "FaceRecognition";
	public const string DetectionEvent = "DetectionEvent";
	#endregion

	#region Module
	public const string Plaque = "Plaque";
	#endregion

	#region System
	public const string BasicDataType = "BasicDataType";
	public const string BasicData = "BasicData";
	public const string Group = "Group";
	public const string GroupItem = "GroupItem";
	public const string Department = "Department";
	public const string DepartmentGate = "DepartmentGate";
	public const string DepartmentPerson = "DepartmentPerson";
	public const string Shift = "Shift";
	public const string ShiftSchedule = "ShiftSchedule";
	#endregion

	#region Events
	public const string Alert = "Alert";
	public const string AlertPerson = "AlertPerson";
	public const string AlertNotificationType = "AlertNotificationType";
	public const string AlertDetail = "AlertDetail";
	public const string AlertDetailGate = "AlertDetailGate";
	public const string AlertSchedule = "AlertSchedule";
	#endregion
}
