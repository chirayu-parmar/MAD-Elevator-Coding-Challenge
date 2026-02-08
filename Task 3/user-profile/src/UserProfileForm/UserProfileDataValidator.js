import * as yup from "yup";

export const schema = yup.object().shape({
  firstName: yup.string().trim().required(),
  lastName: yup.string().trim().required(),
  email: yup.string().trim().email().required(),
  phoneNumber: yup.string().trim().required(),
  country: yup.string().required(),
  state: yup.string().required(),
  Address_Line_1: yup.string().trim().required(),
  city: yup.string().trim().required(),
  postalCode: yup.string().trim().required(),
  birthDate: yup.string().required(),
  hobbies: yup.string().trim().required().max(250),
  favoriteColor: yup.string().required()
});
