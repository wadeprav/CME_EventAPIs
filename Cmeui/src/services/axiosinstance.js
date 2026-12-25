import axios from "axios";

const axiosInstance = axios.create({
  baseURL: "https://cmeadmin1-001-site1.dtempurl.com",
  headers: {
    "Content-Type": "application/json",
    Accept: "*/*",
  },
});

export default axiosInstance;
  
