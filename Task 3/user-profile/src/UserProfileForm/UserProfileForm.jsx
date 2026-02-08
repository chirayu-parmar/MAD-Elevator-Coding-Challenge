import { useEffect, useState } from 'react'
import './UserProfileForm.css'
import { useForm, Controller } from "react-hook-form";
import PhoneInput from 'react-phone-input-2'
import 'react-phone-input-2/lib/style.css'
import { CountryDropdown, RegionDropdown } from "react-country-region-selector";
import { yupResolver } from "@hookform/resolvers/yup";
import { schema } from "./UserProfileDataValidator";

function UserProfile() {

  const DEFAULT_VALUES = {
    firstName: "",
    lastName: "",
    email: "",
    phoneNumber: "",
    phoneCountyCode: "ca",
    country: "Canada",
    state: "",
    Address_Line_1: "",
    Address_Line_2: "",
    city: "",
    postalCode: "",
    hobbies: "",
    favoriteColor: "#3b82f6",
    birthDate: ""
  };

  const { register, control, handleSubmit, reset, getValues, watch, formState: { errors }} = useForm({
    defaultValues: DEFAULT_VALUES, resolver: yupResolver(schema)
  });

  const favoriteColor = watch("favoriteColor") || "#3b82f6";
  const birthDate = watch("birthDate");
  const [showBirthday, setShowBirthday] = useState(false);
  const [isEditing, setIsEditing] = useState(false);
  const [backupProfile, setBackupProfile] = useState(null);
  const [readyToSubmit, setReadyToSubmit] = useState(false);

  function isBirthdayToday(birthDate) {
    if (!birthDate) return false;
    const birthMonth = birthDate.split("-")[1];
    const birthDay = birthDate.split("-")[2];
    const today = new Date();
    return(Number(birthMonth) == Number(today.getMonth() + 1) && Number(birthDay) == Number(today.getDate()));
  }

  function getTextColor(bgColor) {
    if (!bgColor) return "#ffffff";

    const color = bgColor.replace("#", "");
    const r = parseInt(color.substring(0, 2), 16);
    const g = parseInt(color.substring(2, 4), 16);
    const b = parseInt(color.substring(4, 6), 16);

    // Calculate brightness (YIQ formula)
    const brightness = (r * 299 + g * 587 + b * 114) / 1000;

    // If background is dark → white text, else black text
    return brightness < 128 ? "#ffffff" : "#000000";
  }

  const buttonStyle = { 
    backgroundColor: favoriteColor, 
    color: getTextColor(favoriteColor),
    border: `1px solid ${getTextColor(favoriteColor)}`,
  }

  useEffect(() => {
    if (!birthDate) {
      setShowBirthday(false);
      return;
    }
    setShowBirthday(isBirthdayToday(birthDate));
  }, [birthDate]);

  // Load saved profile on page load
  useEffect(() => {
    const saved = localStorage.getItem("profile");
    if (saved) {
      const parsed = JSON.parse(saved);
      reset(parsed);
      setBackupProfile(parsed);
    } else {
      setBackupProfile(getValues());
    }
  }, [reset]);

  const onEdit = () => {
    setBackupProfile(getValues());
    setIsEditing(true);
  };

  const onCancel = () => {
    reset(backupProfile);
    setIsEditing(false);
    setReadyToSubmit(false);
  };

  const onSave = (data) => {
    localStorage.setItem("profile", JSON.stringify(data)); 
    setBackupProfile(data);
    setIsEditing(false);
    setReadyToSubmit(true);
  };

  const onUndo = () => {
    reset(backupProfile);
    setReadyToSubmit(false);
  };

  const onReset = () => {
    localStorage.removeItem("profile");
    reset(DEFAULT_VALUES); 
    setBackupProfile(DEFAULT_VALUES);                
    setIsEditing(false);     
    setReadyToSubmit(false);
  };

  const onSubmitFinal = (data) => {
    // send data to API
    console.log("Submitted:", data);
    setReadyToSubmit(false);
  };
  
  return (
    <main className="page">
      <form className="user-profile">
        {/* onSubmit={handleSubmit(onSave)} */}
        {/* Header */}
        <div className="header">
          <h1 className="page-title">
            User Profile
          </h1>

          {showBirthday && (
            <div className="birthday-banner">
              🎉 Happy Birthday! 🎂
            </div>
          )}
        </div>

        {/* Name Section */}
        <div className='section section-name'>
          <div className="section-row">
            {/* First Name */}
            <div className="field">
              <label htmlFor="firstName" className={errors.firstName ? "label-error" : ""}>
                First Name
                {errors.firstName && (
                  <span className="required-error">(required *)</span>
                )}
              </label>
              <input
                disabled={!isEditing}
                type="text"
                placeholder="First Name"
                {...register("firstName")}
              />
            </div>

            {/* Last Name */}
            <div className="field">
              <label htmlFor="lastName">
                Last Name
                {errors.lastName && (
                  <span className="required-error">(required *)</span>
                )}
              </label>
              <input
                disabled={!isEditing}
                type="text"
                placeholder="Last Name"
                {...register("lastName")}
              />
            </div>
          </div>
        </div>
        
        {/* Contact Information */}
        <div className="section section-contact-information">
          <h2 className="section-title">Contact Information</h2>
          <div className="section-row">
            {/* Email Address */}
            <div className="field">
              <label htmlFor="email">
                Email
                {errors.email && (<span className="required-error">(required *)</span>)}
              </label>
              <input
                disabled={!isEditing}
                type="text"
                placeholder='Email Address'
                {...register("email")}
              />
            </div>

            {/* Phone https://www.youtube.com/watch?v=dtV8fE4jbmY */}
            <div className="field">
              <label htmlFor="phoneNumber">
                Phone Number
                {errors.phoneNumber && (
                  <span className="required-error">(required *)</span>
                )}
              </label>
              <Controller
                name="phoneNumber"
                control={control}
                render={({ field }) => (
                  <PhoneInput
                    country={watch("phoneCountyCode") || "ca"}
                    value={field.value}
                    onChange={field.onChange}
                    onBlur={field.onBlur}
                    disabled={!isEditing} 
                    placeholder=""
                  />
                )}
              />
            </div>
          </div>
        </div>

        {/* Address */}
        <div className="section section-address">
          <h2 className="section-title">Address</h2>
          
          {/* country */}
          <div className="section-row">
            <div className="field full">
              <label htmlFor="country">
                Country
                {errors.country && (<span className="required-error">(required *)</span>)}
              </label>

              <Controller
                name="country"
                control={control}
                render={({ field }) => (
                  <CountryDropdown
                    value={field.value}
                    onChange={field.onChange}
                    onBlur={field.onBlur}
                    disabled={!isEditing}
                  />
                )}
              />
            </div>
          </div>
          
          {/* Line Address 1 */}
          <div className="section-row">
            <div className="field full">
              <label htmlFor="address">
                Address Line 1
                {errors.address && (<span className="required-error">(required *)</span>)}
              </label>
              <input
                disabled={!isEditing}
                type="text"
                placeholder='Street Address'
                {...register("Address_Line_1")}
              />
            </div>
          </div>
          
          {/* Line Address 2*/}
          <div className="Section-row">
            <div className="field full">
              <label htmlFor="aptNumber">Address Line 2</label>
              <input
                disabled={!isEditing}
                type="text"
                placeholder='Apt, Suite, Unit, Building'
                {...register("Address_Line_2")}
              />
            </div>
          </div>

          {/* City / State / Postal Code */}
          <div className="section-row">
            {/* City */}
            <div className="field">
              <label htmlFor="city">
                City
                {errors.city && (<span className="required-error">(required *)</span>)}
              </label>
              <input
                disabled={!isEditing}
                type="text"
                placeholder='City'
                {...register("city")}
              />
            </div>

            {/* State */}
            <div className="field">
              <label htmlFor="state">
                State/Province
                {errors.state && (<span className="required-error">(required *)</span>)}
              </label>
              <Controller
                name="state"
                control={control}
                render={({ field }) => (
                  <RegionDropdown
                    country={watch("country")}
                    value={field.value}
                    onChange={field.onChange}
                    onBlur={field.onBlur}
                    disabled={!isEditing}
                  />
                )}
              />
            </div>

            {/* Postal Code */}
            <div className="field">
              <label htmlFor="postalcode">
                Postal Code
                {errors.postalCode && (
                  <span className="required-error">(required *)</span>
                )}
              </label>
              <input
                disabled={!isEditing}
                type="text"
                placeholder='Postal code'
                {...register("postalCode")}
              />
            </div>
          </div>
        </div>
        
        {/* Basic Information */}
        <div className="section section-basic-infromation">
          <h2 className="section-title">Basic Information</h2>
          
          <div className="section-row">
            {/* Birth Date */}
            <div className="field">
              <label htmlFor="birthDate">
                Birth Date
                {errors.birthDate && (
                  <span className="required-error">(required *)</span>
                )}
              </label>
              <input
                disabled={!isEditing}
                id="birthDate"
                type="date"
                max={new Date().toLocaleDateString("en-CA")}
                {...register("birthDate")}
              />
            </div>

            {/* Favorite Color */}
            <div className="field">
              <label htmlFor="favoriteColor">Favorite Color</label>
              <input
                disabled={!isEditing}
                type="color"
                id="favoriteColor"
                {...register("favoriteColor")}
              />
            </div>
          </div>
          <div className="section-row">
            {/* Hobbies/ Interest */}
            <div className="field full">
              <label htmlFor="hobbies">
                Hobbies/Interests
                {errors.hobbies && (
                  <span className="required-error">(required *)</span>
                )}
              </label>
              <textarea
                disabled={!isEditing}
                id="hobbies"
                placeholder="e.g. Reading, Traveling, Music"
                {...register("hobbies")} />
            </div>
          </div>
        </div>
            
        <div className="button-bar">
          {!isEditing ? (
            <>
            <button type="button" onClick={onEdit} style={buttonStyle}> Edit </button>
            {readyToSubmit && 
              (<button type="button" onClick={handleSubmit(onSubmitFinal)} style={buttonStyle}> Submit</button>)}
            </>
          ) : (
            <>
              <button type="button" onClick={handleSubmit(onSave)} style={buttonStyle}>Save</button>
              <button type="button" onClick={onUndo} style={buttonStyle}>Undo</button>
              <button type="button" onClick={onCancel} style={buttonStyle}>Cancel</button>
              <button type="button" onClick={onReset} style={buttonStyle}>Reset</button>
            </>
          )}
        </div>
      </form>
    </main>
  )
}

export default UserProfile
