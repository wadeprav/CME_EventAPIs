import { createSlice, createAsyncThunk } from "@reduxjs/toolkit";
import { loginApi, registerApi } from "./authService";
import {getStoredToken, isTokenValid, getStoredUser} from './helpers';
import { MOCK_TOKEN } from "./mockUsers";
import toast from "react-hot-toast";

export const login = createAsyncThunk(
  "auth/login",
  async (credentials, { rejectWithValue }) => {
    try {
      return await loginApi(credentials);
    } catch (err) {
      return rejectWithValue(err.message);
    }
  }
);
export const register = createAsyncThunk(
  "auth/register",
  async (formData, { rejectWithValue }) => {
    try {
      return await registerApi(formData);
    } catch (err) {
      return rejectWithValue(
        err.response?.data?.message || "Registration failed"
      );
    }
  }
);

const storedToken = getStoredToken();
const validToken = storedToken && isTokenValid(storedToken);

const initialState = {
  user: validToken ? getStoredUser() : null,
  token: validToken ? storedToken : null,
  status: "idle",
  error: null,
};

const authSlice = createSlice({
  name: "auth",
  initialState,
  reducers: {
    logout(state) {
      state.user = null;
      state.token = null;
      localStorage.removeItem("user");
      localStorage.removeItem("token");
    },
    loginWithMock(state, action) {
      const mockUser = action.payload;
      state.user = mockUser;
      state.token = MOCK_TOKEN;
      state.status = "succeeded";
      state.error = null;
      localStorage.setItem("user", JSON.stringify(mockUser));
      localStorage.setItem("token", MOCK_TOKEN);
      toast.success(`Logged in as ${mockUser.prefix} ${mockUser.firstName} (${mockUser.userRole}) 🎭`);
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(login.pending, (state) => {
        state.status = "loading";
        state.error = null;
      })
      .addCase(login.fulfilled, (state, action) => {
        state.status = "succeeded";
        state.user = action.payload.user;
        state.token = action.payload.token;

        localStorage.setItem("user", JSON.stringify(action.payload.user));
        localStorage.setItem("token", action.payload.token);
      })
      .addCase(login.rejected, (state, action) => {
        state.status = "failed";
        state.error = action.payload;
      })
      .addCase(register.pending, (state) => {
        state.status = "loading";
        state.error = null;
      })
      .addCase(register.fulfilled, (state) => {
        state.status = "succeeded";
        toast.success("Signup successful 🎉, Your account is pending administrator approval. Please wait for activation.");
      })
      .addCase(register.rejected, (state, action) => {
        state.status = "failed";
        state.error = action.payload;
        toast.error("Signup failed 🎉, Please check errors while signup!");
      });
  },
});

export const { logout, loginWithMock } = authSlice.actions;
export default authSlice.reducer;
