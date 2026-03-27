export interface LoginResponse {
  userId: number;
  userCode: string;
  userName: string;
  userType: string;
  active: boolean;
  permissions?: string;
  fullName?: string; 
  email?: string;
  token: string;
}



export interface UserInfo {
  id: number;
  userCode: string;
  fullName: string;
  email: string;
  roleId: number;
  permissionGroupId: number | null;
  isActive: boolean;

  guid?: string;
  photoUrl?: string;
  projectListId?: number | null;
  createdAt?: string;
  updatedAt?: string;
}
