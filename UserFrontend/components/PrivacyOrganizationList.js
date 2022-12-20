import { useState, useEffect } from "react"

const PrivacyOrganizationList = ({ API_URL }) => {
  const [orgs, setOrgs] = useState(null)

  useEffect(() => {
    fetch(`${API_URL}/v1/organization/for_privacy_policy`)
      .then((res) => res.json())
      .then((data) => setOrgs(data))
  }, [API_URL])

  return (
    <ul>
      {(orgs || []).map((org, i) => (
        <li key={i}>{org.name}</li>
      ))}
    </ul>
  )
}

export default PrivacyOrganizationList
